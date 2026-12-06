namespace ByteIO.Sim;

/// <summary>All chip types and the campaign levels.</summary>
public static class Library
{
    static bool Bit(int v, int b) => ((v >> b) & 1) == 1;

    /// <summary>Pin names for a number: Pins("B", 4) is B0, B1, B2, B3 (B0 is the low bit).</summary>
    static string[] Pins(string name, int count) => Enumerable.Range(0, count).Select(b => name + b).ToArray();

    /// <summary>The low <paramref name="count"/> bits of a number, low bit first.</summary>
    static bool[] Bools(int v, int count) => Enumerable.Range(0, count).Select(b => Bit(v, b)).ToArray();

    /// <summary>Test patterns for a number that changes over time: one 0/1 string per bit, low bit first.</summary>
    static string[] Nums(int bits, params int[] values) =>
        Enumerable.Range(0, bits).Select(b => string.Concat(values.Select(v => Bit(v, b) ? '1' : '0'))).ToArray();

    // ---------- I/O models, shared by the chips and the levels that test them ----------

    static readonly string[] Segments = ["A", "B", "C", "D", "E", "F", "G"];
    /// <summary>Segments A to G lit for each digit 0 to 9; 10 to 15 aren't digits and stay dark.</summary>
    static readonly string[] SegFont =
        ["1111110", "0110000", "1101101", "1111001", "0110011", "1011011", "1011111", "1110000",
         "1111111", "1111011", "0000000", "0000000", "0000000", "0000000", "0000000", "0000000"];
    static bool[] Seg7(int v) => SegFont[v].Select(c => c == '1').ToArray();
    static bool Parity(int v) => System.Numerics.BitOperations.PopCount((uint)v) % 2 == 1;

    /// <summary>Debouncer: bit 0 is the output, bit 1 what IN was on the last tick.</summary>
    static int DebounceNext(bool x, int s) => (x == Bit(s, 1) ? (x ? 1 : 0) : s & 1) | (x ? 2 : 0);

    /// <summary>
    /// UART transmitter, held the way the lesson's circuit holds it: bit 0 is SEND from the last tick, bits 1-4
    /// the inverted data still to go (next bit lowest), bit 5 the inverted data bit on the line.
    /// </summary>
    static bool TxLine(int s) => (s & 1) == 0 && (s & 32) == 0;
    static int TxNext(bool[] i, int s) =>
        (i[0] ? 1 : 0) | (i[0] ? (~N(i, 1, 4) & 15) << 1 : (s >> 2 & 7) << 1) | (s >> 1 & 1) << 5;

    /// <summary>
    /// UART receiver: bits 0-3 the last received data, bit 4 READY, bit 5 busy (inside a frame), bits 6-7 the
    /// data bits counted so far, bits 8-10 the last three line samples (bit 8 the newest).
    /// </summary>
    static int RxNext(bool rx, int s)
    {
        bool busy = Bit(s, 5);
        int count = s >> 6 & 3, shift = s >> 8 & 7;
        bool done = busy && count == 3;
        int data = done ? (shift >> 2 & 1) | (shift >> 1 & 1) << 1 | (shift & 1) << 2 | (rx ? 8 : 0) : s & 15;
        bool busyNext = busy ? !done : !rx;
        int countNext = busy ? (count + 1) & 3 : count;
        return data | (done ? 16 : 0) | (busyNext ? 32 : 0) | countNext << 6 | ((shift << 1 | (rx ? 1 : 0)) & 7) << 8;
    }

    /// <summary>Interrupt flag: bit 0 the flag, bit 1 what REQ was on the last tick. A new request beats ACK.</summary>
    static int IrqNext(bool req, bool ack, int s) => ((req && !Bit(s, 1)) || (Bit(s, 0) && !ack) ? 1 : 0) | (req ? 2 : 0);

    public static readonly Dictionary<string, ChipSpec> Chips = new ChipSpec[]
    {
        new() { Name = "NAND", Summary = "Y is 0 only when A and B are both 1, otherwise 1. \"Not AND\": every other gate can be built from NANDs.", Cost = 2, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] && i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOT", Summary = "Flips the signal: Y is 1 when A is 0, and 0 when A is 1.", Cost = 2,  Inputs = ["A"], Outputs = ["Y"], Eval = i => [!i[0]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "AND", Summary = "Y is 1 only when A and B are both 1.", Cost = 3,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] && i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "OR", Summary = "Y is 1 when A or B (or both) is 1.", Cost = 3,   Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] || i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOR", Summary = "Y is 1 only when A and B are both 0. \"Not OR\": like NAND, every other gate can be built from NORs.", Cost = 4, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] || i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XOR", Summary = "Y is 1 when A and B differ, 0 when they are the same.", Cost = 4,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] ^ i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XNOR", Summary = "Y is 1 when A and B are the same, 0 when they differ. An equality check for one bit.", Cost = 5, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] == i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "HALF ADD", Summary = "Adds two bits. SUM is the low bit of A + B, CARRY is 1 when both are 1 (1 + 1 = 10 in binary).", Cost = 6, Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Eval = i => [i[0] ^ i[1], i[0] && i[1]], Category = ChipCategory.Arithmetic },
        new() { Name = "FULL ADD", Summary = "Adds three bits: A + B + CIN. SUM is the low bit, COUT the carry into the next column.", Cost = 9, Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [Bit(s, 0), Bit(s, 1)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "MUX", Summary = "A switch: OUT follows A when SEL is 0, and B when SEL is 1.", Cost = 6, Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Eval = i => [i[0] ? i[2] : i[1]], Category = ChipCategory.Routing },
        new() { Name = "ADD2", Summary = "Adds two 2-bit numbers (0 to 3 each). A0 and B0 are the low bits; S2 S1 S0 is the sum (0 to 6).", Cost = 14, Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 2 : 0) + (i[2] ? 1 : 0) + (i[3] ? 2 : 0); return [Bit(s, 0), Bit(s, 1), Bit(s, 2)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "EQ3", Summary = "EQ is 1 when the 3-bit numbers A and B are equal.", Cost = 12, Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"],
                Eval = i => [i[0] == i[3] && i[1] == i[4] && i[2] == i[5]], Category = ChipCategory.Routing },
        // Buses (shared with ByteCPU): splitting a 4-bit bus into its wires and joining wires into a bus. Only wiring, so free.
        // A steady 1 (shared with ByteCPU): an unwired input already reads 0. Free, like a wire.
        new() { Name = "HIGH", Summary = "Always 1. Wire it to an input that should stay on, like a LOAD that stores on every tick. An input with nothing wired to it reads 0.", Cost = 0,
                Inputs = [], Outputs = ["Y"], Eval = _ => [true], Category = ChipCategory.Routing },
        new() { Name = "SPLIT4", Summary = "Splits a 4-bit bus into its four wires: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = ["IN"], InWidths = [4], Outputs = Pins("B", 4), Eval = i => i, Category = ChipCategory.Routing },
        new() { Name = "JOIN4", Summary = "Joins four wires into a 4-bit bus: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = Pins("B", 4), Outputs = ["OUT"], OutWidths = [4], Eval = i => i, Category = ChipCategory.Routing },
        // I/O parts without memory.
        new() { Name = "ENC4", Summary = "Key encoder: C1 C0 is the number of the highest key that is down (K0 to K3), ANY is 1 while any key is down.", Cost = 14,
                Inputs = Pins("K", 4), Outputs = ["C0", "C1", "ANY"], Category = ChipCategory.Routing,
                Eval = i => { int c = i[3] ? 3 : i[2] ? 2 : i[1] ? 1 : 0; return [Bit(c, 0), Bit(c, 1), i.Any(b => b)]; } },
        new() { Name = "SEG7", Summary = "7-segment decoder: lights the segments A to G that draw the digit D3 D2 D1 D0 (0 to 9). For 10 to 15 every segment stays dark.", Cost = 40,
                Inputs = Pins("D", 4), Outputs = Segments, Category = ChipCategory.Routing, Eval = i => Seg7(N(i, 0, 4)) },
        new() { Name = "PAR4", Summary = "Parity: P is 1 when an odd number of D0 to D3 are 1, so data plus P always holds an even number of ones.", Cost = 12,
                Inputs = Pins("D", 4), Outputs = ["P"], Category = ChipCategory.Routing, Eval = i => [Parity(N(i, 0, 4))] },
        // Same pins and behaviour as ByteMemory's DEC2, so the chips match on a shared board.
        new() { Name = "DEC2", Summary = "Address decoder: the output Y numbered by A1 A0 is 1, the other three are 0. With EN at 0, all four are 0.", Cost = 20,
                Inputs = ["A0", "A1", "EN"], Outputs = ["Y0", "Y1", "Y2", "Y3"], Category = ChipCategory.Routing,
                Eval = i => { int a = N(i, 0, 2); return [i[2] && a == 0, i[2] && a == 1, i[2] && a == 2, i[2] && a == 3]; } },
        // Memory parts: their outputs are what they stored on the previous clock tick.
        new() { Name = "REG", Summary = "Memory: on each clock tick, stores D. Q shows what D was one tick ago.", Cost = 5, Inputs = ["D"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[0] ? 1 : 0, Eval = _ => [false] },
        new() { Name = "TOGGLE", Summary = "Memory: on each clock tick where T is 1, Q flips. When T is 0, Q stays.", Cost = 8, Inputs = ["T"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => s ^ (i[0] ? 1 : 0), Eval = _ => [false] },
        new() { Name = "HOLD", Summary = "Memory: on a tick where LOAD is 1, stores D. Otherwise Q keeps its value.", Cost = 10, Inputs = ["D", "LOAD"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[1] ? (i[0] ? 1 : 0) : s, Eval = _ => [false] },
        new() { Name = "COUNT2", Summary = "Memory: a 2-bit counter. On each tick where EN is 1, Q1 Q0 counts up by one (0, 1, 2, 3, then back to 0).", Cost = 16, Inputs = ["EN"], Outputs = ["Q0", "Q1"], Category = ChipCategory.Memory,
                StateBits = 2, Next = (i, s) => i[0] ? s + 1 : s, Eval = _ => [false, false] },
        // I/O parts with memory.
        new() { Name = "EDGE", Summary = "Edge detector: RISE is 1 for one tick, on the tick IN goes from 0 to 1.", Cost = 12, Inputs = ["IN"], Outputs = ["RISE"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[0] ? 1 : 0, StateEval = (i, s) => [i[0] && s == 0], DirectInputs = [0], Eval = _ => [false] },
        new() { Name = "DEBOUNCE", Summary = "Debouncer: once IN has read the same on two ticks in a row, OUT takes that value from the next tick. A flicker never gets through.", Cost = 20,
                Inputs = ["IN"], Outputs = ["OUT"], Category = ChipCategory.Memory, StateBits = 2, Next = (i, s) => DebounceNext(i[0], s), Eval = _ => [false] },
        new() { Name = "PWM", Summary = "Dimmer: out of every 4 ticks, LED is on for L1 L0 of them (0 is off, 3 is almost full).", Cost = 30, Inputs = ["L0", "L1"], Outputs = ["LED"], Category = ChipCategory.Memory,
                StateBits = 2, Next = (i, s) => s + 1, StateEval = (i, s) => [s < N(i, 0, 2)], DirectInputs = [0, 1], Eval = _ => [false] },
        new() { Name = "SHIFT4", Summary = "Shift register: on each tick every bit moves up one place and IN comes in at Q0, so Q0 is the newest bit and Q3 the oldest.", Cost = 20,
                Inputs = ["IN"], Outputs = Pins("Q", 4), Category = ChipCategory.Memory, StateBits = 4, Next = (i, s) => s << 1 | (i[0] ? 1 : 0), Eval = _ => [false, false, false, false] },
        new() { Name = "PISO4", Summary = "Parallel to serial: on a tick where LOAD is 1, stores D0 to D3. On other ticks the bits move one place down toward OUT and a 0 comes in at the top.", Cost = 40,
                Inputs = [.. Pins("D", 4), "LOAD"], Outputs = ["OUT"], Category = ChipCategory.Memory, StateBits = 4, Next = (i, s) => i[4] ? N(i, 0, 4) : s >> 1, Eval = _ => [false] },
        new() { Name = "TX4", Summary = "UART transmitter: the line TX rests at 1. After a tick with SEND it sends a 0 start bit, then D0 to D3, then goes back to 1.", Cost = 60,
                Inputs = ["SEND", .. Pins("D", 4)], Outputs = ["TX"], Category = ChipCategory.Memory,
                StateBits = 6, Next = (i, s) => TxNext(i, s), StateEval = (_, s) => [TxLine(s)], Eval = _ => [true] },
        new() { Name = "RX4", Summary = "UART receiver: a 0 on an idle line RX starts a frame of 4 data bits, low bit first. Then READY is 1 for a tick and D0 to D3 hold the data until the next frame.", Cost = 90,
                Inputs = ["RX"], Outputs = [.. Pins("D", 4), "READY"], Category = ChipCategory.Memory, StateBits = 11, Next = (i, s) => RxNext(i[0], s), Eval = _ => new bool[5] },
        new() { Name = "IRQ", Summary = "Interrupt flag: a rising edge on REQ sets INT, and it stays set until a tick with ACK. A new request beats ACK.", Cost = 20,
                Inputs = ["REQ", "ACK"], Outputs = ["INT"], Category = ChipCategory.Memory, StateBits = 2, Next = (i, s) => IrqNext(i[0], i[1], s), Eval = _ => [false] },
        // The clock itself, for building memory from NAND gates. The evaluator drives its output.
        new() { Name = "CLK", Summary = "The clock signal: 0 while the logic settles, then a short pulse of 1 on every tick. With it, NAND gates wired in loops can remember, just like a REG.", Cost = 1,
                Inputs = [], Outputs = ["CLK"], Category = ChipCategory.Memory, Eval = _ => [false] },
    }.ToDictionary(c => c.Name);

    /// <summary>
    /// Builds a clocked test from one 0/1 pattern per input and a reference model of the device:
    /// given this tick's inputs and the current state, the model returns the outputs and the next state.
    /// </summary>
    static SequenceTest Seq(string[] patterns, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        int ticks = patterns[0].Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int state = 0;
        for (int t = 0; t < ticks; t++)
        {
            ins[t] = patterns.Select(p => p[t] == '1').ToArray();
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    static int N(bool[] i, int from, int count)
    {
        int v = 0;
        for (int b = 0; b < count; b++) if (i[from + b]) v |= 1 << b;
        return v;
    }

    public static readonly Level[] Levels =
    [
        // ---------- Tutorial: build the basic chips, one lesson at a time ----------
        new() { Id = "not", Kind = LevelKind.Lesson, Title = "NOT", Unlocks = "NOT",
            Inputs = ["A"], Outputs = ["OUT"], Spec = Chips["NOT"].Eval,
            Description = "Every chip starts with a single gate. A NAND outputs 0 only when both of its inputs are 1.\n\nBuild a NOT: OUT must always be the opposite of A. The coach on the board will walk you through it." },
        new() { Id = "and", Kind = LevelKind.Lesson, Title = "AND", Unlocks = "AND",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["AND"].Eval,
            Description = "OUT is 1 only when A and B are both 1.\n\nYou now have NOT. NAND means \"not AND\"..." },
        new() { Id = "or", Kind = LevelKind.Lesson, Title = "OR", Unlocks = "OR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["OR"].Eval,
            Description = "OUT is 1 when A or B (or both) is 1.\n\nHint: A OR B is the same as NOT(NOT A AND NOT B)." },
        new() { Id = "nor", Kind = LevelKind.Lesson, Title = "NOR", Unlocks = "NOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["NOR"].Eval,
            Description = "OUT is 1 only when A and B are both 0.\n\nNOR means \"not OR\", just as NAND means \"not AND\"." },
        new() { Id = "xor", Kind = LevelKind.Lesson, Title = "XOR", Unlocks = "XOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XOR"].Eval,
            Description = "OUT is 1 when A and B differ.\n\nXOR is the heart of binary addition." },
        new() { Id = "xnor", Kind = LevelKind.Lesson, Title = "XNOR", Unlocks = "XNOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XNOR"].Eval,
            Description = "OUT is 1 when A and B are the same.\n\nXNOR is the opposite of XOR: a one-bit equality check." },
        new() { Id = "half", Kind = LevelKind.Lesson, Title = "HALF ADD", Unlocks = "HALF ADD",
            Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Spec = Chips["HALF ADD"].Eval,
            Description = "Add two 1-bit numbers. 1 + 1 = 10 in binary: SUM is the low bit, CARRY the high bit." },
        new() { Id = "full", Kind = LevelKind.Lesson, Title = "FULL ADD", Unlocks = "FULL ADD",
            Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"], Spec = Chips["FULL ADD"].Eval,
            Description = "Add three bits: A + B + CIN. Chain these and you can add numbers of any width.\n\nHint: two half adders and one more gate." },
        new() { Id = "mux", Kind = LevelKind.Lesson, Title = "MUX", Unlocks = "MUX",
            Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Spec = Chips["MUX"].Eval,
            Description = "A multiplexer routes data. When SEL is 0, OUT = A. When SEL is 1, OUT = B." },
        new() { Id = "add2", Kind = LevelKind.Lesson, Title = "ADD2", Unlocks = "ADD2",
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"], Spec = Chips["ADD2"].Eval,
            Description = "Add two 2-bit numbers (0 to 3). A0 and B0 are the low bits. The result S2 S1 S0 goes up to 6." },
        new() { Id = "eq3", Kind = LevelKind.Lesson, Title = "EQ3", Unlocks = "EQ3",
            Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"], Spec = Chips["EQ3"].Eval,
            Description = "EQ is 1 when the 3-bit numbers A and B are equal.\n\nTwo bits are equal when they are NOT different. Finish this and the contract board opens." },

        // ---------- Memory chapter: clocked circuits ----------
        new() { Id = "m-delay", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "Delay line",
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0110100111010010"], (i, s) => ([s == 1], i[0] ? 1 : 0)),
            Description = "Until now every circuit answered instantly. Real chips also remember.\n\nThis board runs on a clock. On every tick the logic settles, then each REG stores what's on its D input and shows it on Q until the next tick.\n\nMake OUT show what IN was one tick ago.\n\nFeeling brave? Skip the REG: the CLK part hands you the clock signal, and NAND gates wired in loops can hold a bit. Two latches in a row, one open while CLK is 0 and one while it is 1, make a flip-flop." },
        new() { Id = "m-toggle", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "TOGGLE", Unlocks = "TOGGLE",
            Inputs = ["T"], Outputs = ["Q"],
            Sequence = Seq(["1101001110110100"], (i, s) => ([s == 1], s ^ (i[0] ? 1 : 0))),
            Description = "Q starts at 0. On every tick where T is 1, Q flips for the next tick. When T is 0 it keeps its value.\n\nHint: feed the REG's own output back into it, through a gate that flips it only when T is 1." },
        new() { Id = "m-hold", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "HOLD", Unlocks = "HOLD",
            Inputs = ["D", "LOAD"], Outputs = ["Q"],
            Sequence = Seq(["1011001101011100", "1000100010010001"], (i, s) => ([s == 1], i[1] ? (i[0] ? 1 : 0) : s)),
            Description = "A register that only listens when told to.\n\nOn a tick where LOAD is 1, store D. Otherwise keep the old value. Q shows what's stored.\n\nHint: a selector can choose between the old value and the new one." },
        new() { Id = "m-count", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "COUNT2", Unlocks = "COUNT2",
            Inputs = ["EN"], Outputs = ["Q0", "Q1"],
            Sequence = Seq(["1111011101111011"], (i, s) => ([(s & 1) == 1, (s & 2) == 2], i[0] ? (s + 1) & 3 : s)),
            Description = "Count clock ticks. Q1 Q0 is a 2-bit number that goes up by one on every tick where EN is 1, wrapping from 3 back to 0.\n\nHint: two REGs hold the count. Adding 1 is a job for a half adder." },

        // ---------- Input chapter: buttons and keyboards ----------
        new() { Id = "i-edge", Kind = LevelKind.Lesson, Chapter = "Input", Title = "Edge detector", Unlocks = "EDGE",
            Inputs = ["IN"], Outputs = ["RISE"],
            Sequence = Seq(["0111001101000111"], (i, s) => ([i[0] && s == 0], i[0] ? 1 : 0)),
            Description = "A button stays 1 for as long as it's held, but a computer usually wants to know the moment it was pressed.\n\nMake RISE 1 on the tick IN goes from 0 to 1, and only on that tick.\n\nHint: remember what IN was on the last tick." },
        new() { Id = "i-debounce", Kind = LevelKind.Lesson, Chapter = "Input", Title = "Debouncer", Unlocks = "DEBOUNCE",
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0101100111011110100011100"], (i, s) => ([Bit(s, 0)], DebounceNext(i[0], s))),
            Description = "Metal contacts bounce: one press reads 1, 0, 1 for a moment before it settles.\n\nOUT starts at 0. Once IN has read the same on two ticks in a row, OUT takes that value from the next tick. Otherwise OUT keeps its value.\n\nHint: compare IN with what it was on the last tick, and only load OUT when they agree." },
        new() { Id = "i-encode", Kind = LevelKind.Lesson, Chapter = "Input", Title = "Key encoder", Unlocks = "ENC4",
            Inputs = Pins("K", 4), Outputs = ["C0", "C1", "ANY"], Spec = Chips["ENC4"].Eval,
            Description = "Four keys, K0 to K3. The computer doesn't want four wires, it wants a key number.\n\nC1 C0 is the number of the key that is down. If several are down, the highest one wins. ANY is 1 while any key is down; with no key down, C1 C0 is 0." },
        new() { Id = "i-scan", Kind = LevelKind.Lesson, Chapter = "Input", Title = "Keyboard scanner",
            Inputs = ["COL0", "COL1"], Outputs = ["ROW0", "ROW1", "ROW2", "ROW3", "HIT", "K0", "K1", "K2"],
            Sequence = Seq(["000000000001000101000100", "100010000000000001000100"],
                (i, s) => ([s == 0, s == 1, s == 2, s == 3, i[0] || i[1], i[1], Bit(s, 0), Bit(s, 1)], (s + 1) & 3)),
            Description = "A keyboard is a grid: 8 keys on 4 row wires and 2 column wires. Each key joins its row to its column when it's down.\n\nPower one row per tick, ROW0 on the first tick, then ROW1, ROW2, ROW3 and round again, and read the columns: COL0 or COL1 is 1 when a key on the powered row is down.\n\nHIT is 1 when either column is. K2 K1 is the row being powered and K0 is the column (COL1 wins), so K2 K1 K0 is the key number, 0 to 7." },

        // ---------- Output chapter: lamps and displays ----------
        new() { Id = "o-pwm", Kind = LevelKind.Lesson, Chapter = "Output", Title = "LED dimmer", Unlocks = "PWM",
            Inputs = ["L0", "L1"], Outputs = ["LED"],
            Sequence = Seq(Nums(2, 3, 3, 3, 3, 1, 1, 1, 1, 2, 2, 2, 2, 0, 0, 0, 0, 2, 2, 2, 2), (i, s) => ([s < N(i, 0, 2)], (s + 1) & 3)),
            Description = "An LED is either on or off, but switch it fast enough and your eye sees it dimmed.\n\nCount ticks round from 0 to 3. Light the LED while the count is less than the brightness L1 L0: level 0 is off, level 3 is on for 3 ticks out of 4.\n\nHint: a counter and a comparison." },
        new() { Id = "o-seg", Kind = LevelKind.Lesson, Chapter = "Output", Title = "7-segment decoder", Unlocks = "SEG7",
            Inputs = Pins("D", 4), Outputs = Segments, Spec = Chips["SEG7"].Eval, Cases = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9],
            Description = "A digit display has seven bars, A at the top, then clockwise B, C, D, E, F, and G across the middle.\n\nLight the bars that draw the digit D3 D2 D1 D0, from 0 to 9. Numbers 10 to 15 aren't digits, so they're not tested: whatever your circuit shows for them is fine, and that freedom makes it much smaller." },
        new() { Id = "o-mux", Kind = LevelKind.Lesson, Chapter = "Output", Title = "Display controller",
            Inputs = [.. Pins("X", 4), .. Pins("Y", 4)], Outputs = [.. Segments, "DIG0", "DIG1"],
            Sequence = Seq([.. Nums(4, 1, 1, 1, 1, 4, 4, 4, 4, 9, 9, 9, 9, 0, 0, 7, 7), .. Nums(4, 2, 2, 2, 2, 2, 2, 2, 2, 5, 5, 5, 5, 8, 8, 3, 3)],
                (i, s) => ([.. Seg7(N(i, s * 4, 4)), s == 0, s == 1], 1 - s)),
            Description = "Two digits, but only one set of segment wires: real displays take turns, faster than the eye can follow.\n\nOn the first tick show digit X and switch on DIG0. On the next, show digit Y and switch on DIG1. Then X again, and so on." },

        // ---------- Serial chapter: one wire, one bit at a time ----------
        new() { Id = "s-parity", Kind = LevelKind.Lesson, Chapter = "Serial", Title = "Parity", Unlocks = "PAR4",
            Inputs = Pins("D", 4), Outputs = ["P"], Spec = Chips["PAR4"].Eval,
            Description = "Bits sent down a wire sometimes flip on the way. A parity bit catches one flip.\n\nP is 1 when an odd number of D0 to D3 are 1, so the data plus P always holds an even number of ones." },
        new() { Id = "s-sipo", Kind = LevelKind.Lesson, Chapter = "Serial", Title = "Shift register", Unlocks = "SHIFT4",
            Inputs = ["IN"], Outputs = Pins("Q", 4),
            Sequence = Seq(["0110100111010010"], (i, s) => (Bools(s, 4), (s << 1 | (i[0] ? 1 : 0)) & 15)),
            Description = "Bits arrive on one wire, one per tick. Collect them so you can read four at once.\n\nOn every tick, Q0 takes IN, Q1 takes the old Q0, Q2 the old Q1 and Q3 the old Q2. Everything starts at 0." },
        new() { Id = "s-piso", Kind = LevelKind.Lesson, Chapter = "Serial", Title = "Parallel to serial", Unlocks = "PISO4",
            Inputs = [.. Pins("D", 4), "LOAD"], Outputs = ["OUT"],
            Sequence = Seq([.. Nums(4, 13, 13, 0, 7, 7, 2, 6, 6, 1, 15, 3, 10, 10, 0, 0, 5, 5, 5), "100000100001000010"],
                (i, s) => ([Bit(s, 0)], i[4] ? N(i, 0, 4) : s >> 1)),
            Description = "The other way round: send four bits down one wire.\n\nOn a tick where LOAD is 1, store D0 to D3. On every other tick, each stored bit moves one place down and a 0 comes in at the top. OUT shows the lowest stored bit, so D0, D1, D2 and D3 come out one after another.\n\nHint: in front of each REG, a MUX picks between loading and shifting." },
        new() { Id = "s-tx", Kind = LevelKind.Lesson, Chapter = "Serial", Title = "UART transmitter", Unlocks = "TX4",
            Inputs = ["SEND", .. Pins("D", 4)], Outputs = ["TX"],
            Sequence = Seq(["010000000100000000100000", .. Nums(4, 3, 5, 3, 3, 0, 15, 8, 8, 1, 12, 12, 7, 7, 7, 0, 0, 2, 2, 9, 9, 9, 4, 4, 4)],
                (i, s) => ([TxLine(s)], TxNext(i, s))),
            Description = "A UART sends a number down a single wire. The line rests at 1.\n\nSEND is a one-tick pulse. On the tick after it, TX sends a start bit (0), then D0, D1, D2 and D3 on the next four ticks, as they were on the SEND tick. Then the line goes back to 1, which doubles as the stop bit.\n\nHint: store the data upside down in a PISO4, so the zeros it shifts in come out as the resting 1." },
        new() { Id = "s-rx", Kind = LevelKind.Lesson, Chapter = "Serial", Title = "UART receiver", Unlocks = "RX4",
            Inputs = ["RX"], Outputs = [.. Pins("D", 4), "READY"],
            Sequence = Seq(["1100101111101110101100111"], (i, s) => (Bools(s, 5), RxNext(i[0], s))),
            Description = "Now the other end of the wire. While the line rests at 1, a 0 is a start bit, and the next four ticks bring D0, D1, D2 and D3.\n\nOn the tick after the last data bit, show all four on D0 to D3 and make READY 1 for that one tick. Keep D0 to D3 until the next frame is complete.\n\nHint: a busy flag, a counter for the data bits, a shift register and four HOLDs." },

        // ---------- Ports and interrupts: how the processor reaches all of this ----------
        new() { Id = "p-dec", Kind = LevelKind.Lesson, Chapter = "Ports and interrupts", Title = "Address decoder", Unlocks = "DEC2",
            Inputs = ["A0", "A1", "EN"], Outputs = ["Y0", "Y1", "Y2", "Y3"], Spec = Chips["DEC2"].Eval,
            Description = "A processor talks to every device over the same wires and picks one with an address.\n\nWhile EN is 1, light the output numbered by A1 A0 (Y0 to Y3) and no other. While EN is 0, all four stay 0." },
        new() { Id = "p-port", Kind = LevelKind.Lesson, Chapter = "Ports and interrupts", Title = "Output port",
            Inputs = ["A0", "A1", "WR", .. Pins("D", 4)], Outputs = Pins("Q", 4),
            Sequence = Seq([.. Nums(2, 0, 2, 2, 1, 2, 3, 2, 2, 0, 2, 2, 1), "011101110111", .. Nums(4, 9, 6, 6, 4, 11, 3, 3, 3, 12, 1, 1, 8)],
                (i, s) => (Bools(s, 4), i[2] && N(i, 0, 2) == 2 ? N(i, 3, 4) : s)),
            Description = "This device lives at port 2.\n\nWhen the processor writes (WR is 1) to address 2 (A1 A0), store D0 to D3 and show them on Q0 to Q3 from the next tick. Writes to any other port are for other devices: ignore them." },
        new() { Id = "p-irq", Kind = LevelKind.Lesson, Chapter = "Ports and interrupts", Title = "Interrupt flag", Unlocks = "IRQ",
            Inputs = ["REQ", "ACK"], Outputs = ["INT"],
            Sequence = Seq(["0110000111111000011001100", "0000110000001100000100110"], (i, s) => ([Bit(s, 0)], IrqNext(i[0], i[1], s))),
            Description = "Instead of the processor asking every device \"anything new?\" over and over, a device can raise its hand.\n\nOn the tick REQ goes from 0 to 1, set INT from the next tick. INT stays set until a tick where the processor answers with ACK. If a new request and ACK come on the same tick, the request wins, so it never gets lost." },
        new() { Id = "p-pic", Kind = LevelKind.Lesson, Chapter = "Ports and interrupts", Title = "Interrupt controller",
            Inputs = ["REQ0", "REQ1", "M0", "M1", "ACK"], Outputs = ["INT", "VEC"],
            Sequence = Seq(["011000000001100000011000", "001100000110000001100000", "111111111111110000001111", "111111111110111111111111", "000010100000101000100110"],
                (i, s) =>
                {
                    bool a0 = Bit(s, 0) && i[2], a1 = Bit(s, 2) && i[3], vec = !a0 && a1;
                    return ([a0 || a1, vec], IrqNext(i[0], i[4] && a0, s & 3) | IrqNext(i[1], i[4] && vec, s >> 2 & 3) << 2);
                }),
            Description = "Two devices, one interrupt line to the processor.\n\nEach request line REQ0 and REQ1 has its own flag, set by a rising edge. M0 and M1 are masks: a flag only counts while its mask is 1. INT is 1 while any flag counts. VEC says which device to serve: 0 for device 0, 1 for device 1, and device 0 goes first when both count.\n\nACK clears the flag VEC points at, and only while INT is 1." },

        // ---------- Contracts: real devices for (fictional) clients ----------
        new() { Id = "fridge-door", Kind = LevelKind.Contract, Budget = 18, Title = "Fridge door module",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 150,
            Inputs = ["DOOR", "TIMER", "MUTE"], Outputs = ["LIGHT", "ALARM"],
            Spec = i => [i[0], i[0] && i[1] && !i[2]],
            Description = "Our new smart fridge needs its door logic.\n\nWhen the DOOR is open (1), the LIGHT comes on. TIMER goes to 1 once the door has been open for 30 seconds: if the door is open and the timer has run out, sound the ALARM. Owners can silence the alarm with the MUTE button." },
        new() { Id = "brew", Kind = LevelKind.Contract, Budget = 36, Title = "Espresso interlock",
            Client = "Brewmaster", Contact = "Teo Vance, hardware", Payout = 200,
            Inputs = ["WATER", "BEANS", "CUP", "BUTTON"], Outputs = ["BREW", "REFILL", "NO_CUP"],
            Spec = i => [i[0] && i[1] && i[2] && i[3], !i[0] || !i[1], i[3] && !i[2]],
            Description = "Customers keep brewing onto the drip tray.\n\nOnly BREW when there is WATER, there are BEANS, a CUP is in place and the BUTTON is pressed. Light the REFILL lamp whenever the water or the beans run out. If someone presses the BUTTON without a CUP, light the NO_CUP lamp so they know why nothing happens." },
        new() { Id = "fridge-cool", Kind = LevelKind.Contract, Budget = 28, Title = "Compressor control",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 250,
            Inputs = ["TEMP_HI", "DEFROST", "DOOR"], Outputs = ["COOL", "FAN"],
            Spec = i => { bool cool = i[0] && !i[1]; return [cool, cool || (i[2] && !i[1])]; },
            Description = "The door module was perfect. Now the cooling.\n\nRun the compressor (COOL) when the temperature is too high (TEMP_HI), but never during a DEFROST cycle. The FAN runs whenever the compressor does, and also while the DOOR is open so cold air keeps circulating, except during a defrost, when it would blow warm air onto the food." },
        new() { Id = "garage", Kind = LevelKind.Contract, Budget = 40, Title = "Garage door safety",
            Client = "SafeHaven Doors", Contact = "Ruth Okafor, safety engineer", Payout = 300, MinCredits = 250,
            Inputs = ["OPEN", "CLOSE", "BLOCKED"], Outputs = ["UP", "DOWN"],
            Spec = i => [i[0] || (i[1] && i[2]), i[1] && !i[2] && !i[0]],
            Description = "Safety first. The door has two buttons and a light beam that reports BLOCKED when something is under it.\n\nDrive the motor UP when OPEN is pressed, or when CLOSE is pressed but the path is blocked (back off!). Drive it DOWN only when CLOSE is pressed, nothing is blocking, and OPEN is not pressed." },
        new() { Id = "keypad", Kind = LevelKind.Contract, Budget = 35, Title = "Keypad lock",
            Client = "Harbor Security", Contact = "Ines Duarte, field ops", Payout = 350, MinCredits = 250,
            Inputs = ["K0", "K1", "K2", "ARMED"], Outputs = ["UNLOCK", "ALARM"],
            Spec = i => { bool code = i[0] && !i[1] && i[2]; return [code, i[3] && !code]; },
            Description = "Our warehouse keypad sends a 3-bit code on K0 (low bit) to K2. The secret code is 5, which is 101 in binary.\n\nUNLOCK when the code is exactly 5. If the system is ARMED and the code is wrong, raise the ALARM." },
        new() { Id = "elevator", Kind = LevelKind.Contract, Budget = 30, Title = "Floor arrival",
            Client = "Skyward Lifts", Contact = "Jun Park, controls", Payout = 400, MinCredits = 700,
            Inputs = ["CUR0", "CUR1", "CUR2", "DST0", "DST1", "DST2"], Outputs = ["STOP"],
            Spec = i => [N(i, 0, 3) == N(i, 3, 3)],
            Description = "Our lifts serve 8 floors. The car reports its current floor on CUR (3 bits, CUR0 is the low bit) and the passenger's destination on DST.\n\nSignal STOP when the car has arrived at the destination floor." },
        new() { Id = "icemaker", Kind = LevelKind.Contract, Budget = 30, Title = "Ice dispenser",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 380, MinCredits = 700,
            Inputs = ["MODE", "CUBED", "CRUSHED", "LOCK"], Outputs = ["CHUTE"],
            Spec = i => [!i[3] && (i[0] ? i[2] : i[1])],
            Description = "Premium models dispense two kinds of ice.\n\nMODE picks the type: 0 means cubed, 1 means crushed. Open the CHUTE when the selected type is requested (CUBED or CRUSHED), unless the child LOCK is on." },
        new() { Id = "vending", Kind = LevelKind.Contract, Budget = 50, Title = "Coin counter",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 450, MinCredits = 700,
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["T0", "T1", "T2", "VEND"],
            Spec = i => { int t = N(i, 0, 2) + N(i, 2, 2); return [Bit(t, 0), Bit(t, 1), Bit(t, 2), t >= 3]; },
            Description = "Our machines take coins in two slots. Each slot reports how many coins it holds, 0 to 3, as a 2-bit number (A1 A0 and B1 B0).\n\nShow the TOTAL on T2 T1 T0 and VEND once the total reaches 3 coins, the price of a snack." },
        new() { Id = "crossing", Kind = LevelKind.Contract, Budget = 40, Title = "Pedestrian crossing",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 500, MinCredits = 700,
            Inputs = ["WALK", "NIGHT", "SIREN"], Outputs = ["WALK_GO", "CAR_GO", "ALL_RED"],
            Spec = i => { bool walk = i[0] && !i[1] && !i[2]; return [walk, !walk && !i[2], i[2]]; },
            Description = "A crossing for a busy street.\n\nPedestrians get WALK_GO when someone pressed WALK, except at NIGHT (the crossing is closed) and whenever an emergency SIREN is near. Cars get CAR_GO whenever pedestrians don't, except during a siren: then every light shows ALL_RED." },

        // ---------- More jobs for the random contract board ----------
        new() { Id = "seatbelt", Kind = LevelKind.Contract, Budget = 26, Title = "Seatbelt chime",
            Client = "Northway Motors", Contact = "Ola Brandt, cabin electronics", Payout = 160,
            Inputs = ["IGNITION", "SEAT", "BELT", "DOOR"], Outputs = ["CHIME"],
            Spec = i => [i[0] && ((i[1] && !i[2]) || i[3])],
            Description = "Every car needs one.\n\nSound the CHIME when the IGNITION is on and someone is in the SEAT, but their BELT isn't buckled. With the ignition on, it also chimes while a DOOR is open." },
        new() { Id = "stairs", Kind = LevelKind.Contract, Budget = 30, Title = "Three-way stair light",
            Client = "Casa Lights", Contact = "Pia Romero, installer", Payout = 180,
            Inputs = ["DOWN_SW", "MID_SW", "UP_SW", "MASTER"], Outputs = ["LIGHT"],
            Spec = i => [(i[0] ^ i[1] ^ i[2]) && !i[3]],
            Description = "A light switch at the bottom of the stairs, one on the landing and one at the top. Flipping any one of them must toggle the LIGHT.\n\nThe house also has a MASTER off switch: when it's on, the light stays off whatever the stair switches say." },
        new() { Id = "doorbell", Kind = LevelKind.Contract, Budget = 20, Title = "Smart doorbell",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 170,
            Inputs = ["PRESS", "MOTION", "NIGHT"], Outputs = ["CHIME", "CAMERA", "LAMP"],
            Spec = i => [i[0], i[0] || i[1], (i[0] || i[1]) && i[2]],
            Description = "Our doorbell does three things.\n\nCHIME when the button is PRESSed. Turn the CAMERA on when the button is pressed or there is MOTION on the porch. Switch the porch LAMP on for motion or a press, but only at NIGHT." },
        new() { Id = "sprinkler", Kind = LevelKind.Contract, Budget = 30, Title = "Garden sprinkler",
            Client = "GreenThumb", Contact = "Noor Aziz, irrigation", Payout = 190,
            Inputs = ["DRY", "RAIN", "DAY", "MANUAL"], Outputs = ["WATER"],
            Spec = i => [!i[1] && ((i[0] && !i[2]) || i[3])],
            Description = "Water the lawn only when it needs it.\n\nOpen the valve (WATER) when the soil is DRY, it isn't RAINing, and it isn't DAYtime (watering at night wastes less). The gardener can also turn it on by hand with MANUAL, but never while it's raining." },
        new() { Id = "washer", Kind = LevelKind.Contract, Budget = 24, Title = "Washer door lock",
            Client = "Spinner Home", Contact = "Lena Voss, appliance safety", Payout = 260, MinCredits = 250,
            Inputs = ["RUNNING", "WATER", "HANDLE"], Outputs = ["LOCKED", "OPEN"],
            Spec = i => { bool locked = i[0] || i[1]; return [locked, i[2] && !locked]; },
            Description = "Nobody wants a flooded laundry room.\n\nKeep the door LOCKED while the drum is RUNNING or there is still WATER inside. When the HANDLE is pulled and the door isn't locked, OPEN it." },
        new() { Id = "microwave", Kind = LevelKind.Contract, Budget = 32, Title = "Microwave interlock",
            Client = "Kitchenly", Contact = "Omar Said, product safety", Payout = 280, MinCredits = 250,
            Inputs = ["SHUT", "START", "TIME_LEFT"], Outputs = ["HEAT", "LAMP"],
            Spec = i => { bool heat = i[0] && i[1] && i[2]; return [heat, !i[0] || heat]; },
            Description = "The magnetron must never run with the door open.\n\nHEAT only when the door is SHUT, START was pressed and there is TIME_LEFT on the timer. The inside LAMP is on while the door is open, and while heating." },
        new() { Id = "charger", Kind = LevelKind.Contract, Budget = 32, Title = "Battery charger",
            Client = "VoltCell", Contact = "Tariq Lund, power systems", Payout = 300, MinCredits = 250,
            Inputs = ["PLUGGED", "FULL", "HOT"], Outputs = ["CHARGE", "GREEN", "RED"],
            Spec = i => [i[0] && !i[1] && !i[2], i[0] && i[1], i[2]],
            Description = "A charger for our power banks.\n\nCHARGE while PLUGGED in, unless the battery is already FULL or running HOT. Light the GREEN lamp when it's plugged in and full. Light the RED lamp whenever it's too hot." },
        new() { Id = "drone", Kind = LevelKind.Contract, Budget = 24, Title = "Return-to-home",
            Client = "SkyBee Drones", Contact = "Mei Tan, flight software", Payout = 280, MinCredits = 250,
            Inputs = ["BATT_LOW", "NO_SIG", "MANUAL"], Outputs = ["RETURN", "BEEP"],
            Spec = i => [(i[0] || i[1]) && !i[2], i[0]],
            Description = "Our drones keep flying away.\n\nFly home (RETURN) when the battery is low (BATT_LOW) or the controller signal is lost (NO_SIG), unless the pilot has taken MANUAL control. BEEP whenever the battery is low." },
        new() { Id = "pool", Kind = LevelKind.Contract, Budget = 24, Title = "Pool gate alarm",
            Client = "AquaSafe", Contact = "Ivo Petrov, safety", Payout = 260, MinCredits = 250,
            Inputs = ["GATE", "ADULT", "NIGHT"], Outputs = ["ALARM"],
            Spec = i => [i[0] && (!i[1] || i[2])],
            Description = "Kids and pools don't mix.\n\nSound the ALARM when the pool GATE opens and no ADULT is nearby. At NIGHT the alarm sounds for any open gate, adult or not." },
        new() { Id = "voter", Kind = LevelKind.Contract, Budget = 40, Title = "Triple-redundant sensor",
            Client = "Orbital Avionics", Contact = "Freya Holm, avionics", Payout = 480, MinCredits = 700,
            Inputs = ["A", "B", "C"], Outputs = ["VOTE", "FAULT"],
            Spec = i => { int n = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [n >= 2, n is 1 or 2]; },
            Description = "Aircraft carry three copies of every critical sensor.\n\nVOTE is whatever at least two of A, B and C agree on. Raise FAULT when the three sensors don't all agree.\n\nHint: count the ones. You have a chip that counts three bits." },
        new() { Id = "decoder", Kind = LevelKind.Contract, Budget = 60, Title = "Sign segment decoder",
            Client = "Lumina Signs", Contact = "Rafael Cruz, LED signs", Payout = 520, MinCredits = 700,
            Inputs = ["S0", "S1", "EN"], Outputs = ["L0", "L1", "L2", "L3"],
            Spec = i => { int s = N(i, 0, 2); return [i[2] && s == 0, i[2] && s == 1, i[2] && s == 2, i[2] && s == 3]; },
            Description = "Our shop sign has four lamps. The controller sends a lamp number on S1 S0 (0 to 3).\n\nLight exactly that lamp (L0 to L3) while the sign is ENabled, and none of them when it isn't." },
        new() { Id = "greenhouse", Kind = LevelKind.Contract, Budget = 30, Title = "Greenhouse climate",
            Client = "GreenThumb", Contact = "Noor Aziz, irrigation", Payout = 450, MinCredits = 700,
            Inputs = ["T0", "T1", "WIND"], Outputs = ["VENT", "HEATER"],
            Spec = i => { int t = N(i, 0, 2); return [t >= 2 && !i[2], t == 0]; },
            Description = "The sprinklers worked out. Now the greenhouse.\n\nThe thermometer reports a temperature level from 0 (cold) to 3 (hot) on T1 T0. Open the VENT at level 2 or above, but never in strong WIND. Run the HEATER at level 0." },
        new() { Id = "mux4", Kind = LevelKind.Contract, Budget = 45, Title = "4-way data selector",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 650, MinCredits = 1400,
            Inputs = ["SEL0", "SEL1", "D0", "D1", "D2", "D3"], Outputs = ["OUT"],
            Spec = i => [i[2 + N(i, 0, 2)]],
            Description = "Our router picks one of four data lines.\n\nSEL1 SEL0 is a line number from 0 to 3. Pass that data line (D0 to D3) through to OUT." },
        new() { Id = "pinball", Kind = LevelKind.Contract, Budget = 45, Title = "Score adder",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 650, MinCredits = 1400,
            Inputs = ["A0", "A1", "B0", "B1", "CIN"], Outputs = ["S0", "S1", "COUT"],
            Spec = i => { int t = N(i, 0, 2) + N(i, 2, 2) + (i[4] ? 1 : 0); return [Bit(t, 0), Bit(t, 1), Bit(t, 2)]; },
            Description = "Our score counter is built from 2-bit slices chained together.\n\nAdd A (A1 A0) and B (B1 B0) plus the carry coming in from the slice below (CIN). Output the 2-bit sum on S1 S0 and the carry out to the next slice on COUT." },
        new() { Id = "vault", Kind = LevelKind.Contract, Budget = 36, Title = "Two-person vault",
            Client = "Ironclad Bank", Contact = "Victor Hale, security", Payout = 600, MinCredits = 1400,
            Inputs = ["KEY_A", "KEY_B", "TIMELOCK"], Outputs = ["OPEN", "ALERT"],
            Spec = i => [i[0] && i[1] && !i[2], i[2] && (i[0] || i[1])],
            Description = "Our vault needs two managers turning their keys at the same time.\n\nOPEN only when KEY_A and KEY_B are both turned and the TIMELOCK isn't active. If anyone turns a key while the time lock is active, send an ALERT to the security desk." },

        // ---------- Clocked contracts (need the memory chapter) ----------
        new() { Id = "bike-light", Kind = LevelKind.Contract, Budget = 16, Title = "Bike light",
            Client = "Pedalo Bikes", Contact = "Finn Ekberg, e-bikes", Payout = 140,
            Inputs = ["DARK", "MOVING", "BUTTON", "BRAKE"], Outputs = ["LIGHT", "REAR"],
            Spec = i => { bool light = i[2] || (i[0] && i[1]); return [light, light || i[3]]; },
            Description = "Our e-bike lights should look after themselves.\n\nSwitch the LIGHT on when it's DARK and the bike is MOVING. The rider can also force it on with the BUTTON at any time. The REAR light is on whenever the headlight is, and also while the BRAKE is pulled." },
        new() { Id = "dryer", Kind = LevelKind.Contract, Budget = 12, Title = "Hand dryer",
            Client = "DryJet", Contact = "Kim Sandoval, product design", Payout = 130,
            Inputs = ["HANDS", "HOT"], Outputs = ["FAN", "HEATER"],
            Spec = i => [i[0] || i[1], i[0] && !i[1]],
            Description = "A dryer for public washrooms.\n\nRun the FAN while HANDS are under it. The HEATER runs too, except when the element is already too HOT. While the element is too hot, keep the FAN running to cool it down, even with no hands there." },
        new() { Id = "gray", Kind = LevelKind.Contract, Budget = 14, Title = "Rotary encoder",
            Client = "Rotor Instruments", Contact = "Hugo Feld, sensors", Payout = 400, MinCredits = 700,
            Inputs = ["B0", "B1", "B2"], Outputs = ["G0", "G1", "G2"],
            Spec = i => [i[0] ^ i[1], i[1] ^ i[2], i[2]],
            Description = "Our volume knob reports its position as a 3-bit number on B2 B1 B0. When two bits flip at once, the reader sometimes catches one before the other and the volume jumps.\n\nConvert the position to Gray code, where only one bit changes per step: G2 = B2, G1 = B2 XOR B1 and G0 = B1 XOR B0." },
        new() { Id = "press", Kind = LevelKind.Contract, Budget = 20, Title = "Press detector",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 460, MinCredits = 700, Requires = ["m-delay"],
            Inputs = ["PRESS"], Outputs = ["PULSE"],
            Sequence = Seq(["0111001101000111"], (i, s) => ([i[0] && s == 0], i[0] ? 1 : 0)),
            Description = "Holding the doorbell button rings it over and over. We only want one ring per press.\n\nSend a PULSE on the tick the button goes from released to PRESSed, and only on that tick." },
        new() { Id = "blinker", Kind = LevelKind.Contract, Budget = 24, Title = "Turn signal",
            Client = "Northway Motors", Contact = "Ola Brandt, cabin electronics", Payout = 500, MinCredits = 700, Requires = ["m-toggle"],
            Inputs = ["TURN"], Outputs = ["LAMP"],
            Sequence = Seq(["0111111100111110"], (i, s) => ([s == 1], i[0] ? 1 - s : 0)),
            Description = "The seatbelt chime was spot on. Now the indicator.\n\nWhile the TURN stalk is on, the LAMP blinks: on one tick, off the next, starting with off. When the stalk goes back, the lamp turns off and the next blink starts from off again." },
        new() { Id = "turnstile", Kind = LevelKind.Contract, Budget = 30, Title = "Metro turnstile",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 520, MinCredits = 700, Requires = ["m-hold"],
            Inputs = ["COIN", "PUSH"], Outputs = ["OPEN"],
            Sequence = Seq(["0100001000100100", "0010010100110010"], (i, s) => ([s == 1], i[0] ? 1 : i[1] ? 0 : s)),
            Description = "The classic.\n\nThe turnstile starts locked. A COIN unlocks it (OPEN from the next tick). Pushing through (PUSH) while it's open locks it again. Pushing a locked turnstile does nothing, and a coin always wins if both happen at once." },
        new() { Id = "traffic", Kind = LevelKind.Contract, Budget = 50, Title = "Traffic light cycle",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 650, MinCredits = 1400, Requires = ["m-count"],
            Inputs = ["RUN"], Outputs = ["GREEN", "AMBER", "RED"],
            Sequence = Seq(["1111111101111111"], (i, s) => ([s == 0, s is 1 or 3, s is 2 or 3], i[0] ? (s + 1) & 3 : s)),
            Description = "A four-phase traffic light: GREEN, then AMBER, then RED, then RED and AMBER together, then back to GREEN.\n\nThe light moves to the next phase on every tick while RUN is on, and stays put while it's off. It starts on GREEN." },
        new() { Id = "credit", Kind = LevelKind.Contract, Budget = 50, Title = "Coin credit",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 620, MinCredits = 1400, Requires = ["m-count"],
            Inputs = ["COIN"], Outputs = ["VEND"],
            Sequence = Seq(["0101101100111010"], (i, s) => ([i[0] && s == 2], i[0] ? (s == 2 ? 0 : s + 1) : s)),
            Description = "The coin counter was a hit. The new machines take one coin at a time.\n\nCount the coins as they come in. On the tick the third coin arrives, VEND, and start counting from zero again." },

        new() { Id = "debounce", Kind = LevelKind.Contract, Budget = 16, Title = "Button debouncer",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 460, MinCredits = 700, Requires = ["m-delay"],
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0101100111011110"], (i, s) => ([i[0] && s == 1], i[0] ? 1 : 0)),
            Description = "Our flipper buttons chatter: one press flickers on and off for a moment before it settles.\n\nOnly pass a press through when it's real: OUT is 1 on a tick where IN is 1 and was also 1 on the tick before." },

        // Bitsy Robotics: a garage startup and its parcel robot, from the first job to the production run.
        new() { Id = "bitsy-bump", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Bumpers",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 200,
            Inputs = ["BUMP_L", "BUMP_R"], Outputs = ["STOP", "TURN_L", "TURN_R"],
            Spec = i => [i[0] || i[1], i[1] && !i[0], i[0] && !i[1]],
            Description = "We're two people in a garage building Bitsy, a little robot that carries parcels around offices. Our prototype keeps driving into walls.\n\nBitsy has a bumper on each side. STOP whenever either one is pressed. If only the left bumper (BUMP_L) hits, TURN_R away from it; if only the right one hits, TURN_L. If both hit, just stop." },
        new() { Id = "bitsy-line", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Line follower",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 240, Requires = ["bitsy-bump"],
            Inputs = ["SEN_L", "SEN_C", "SEN_R"], Outputs = ["MOTOR_L", "MOTOR_R", "LOST"],
            Spec = i => [i[1] || i[2], i[1] || i[0], !i[0] && !i[1] && !i[2]],
            Description = "No more dents in the walls, thank you! Next, Bitsy should follow the tape lines we stuck on the office floor.\n\nThree sensors look down: SEN_L, SEN_C and SEN_R are 1 when they see the line. Run the left motor (MOTOR_L) when the centre or right sensor sees it, and the right motor (MOTOR_R) when the centre or left one does. That steers Bitsy back onto the line. If no sensor sees it, Bitsy is LOST." },
        new() { Id = "bitsy-battery", Kind = LevelKind.Contract, Budget = 24, Story = true, Title = "Battery check",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 320, MinCredits = 250, Requires = ["bitsy-line"],
            Inputs = ["B0", "B1", "DOCKED"], Outputs = ["GO_HOME", "CHARGE", "LOW"],
            Spec = i => { int b = N(i, 0, 2); return [b <= 1 && !i[2], i[2] && b < 3, b == 0]; },
            Description = "We showed Bitsy to our first real customer, and it ran out of power halfway across their office. Embarrassing.\n\nThe battery reports its level from 0 (empty) to 3 (full) on B1 B0. At level 1 or below, GO_HOME unless Bitsy is already DOCKED. While docked, CHARGE until the level reaches 3. Light the LOW lamp at level 0." },
        new() { Id = "bitsy-brake", Kind = LevelKind.Contract, Budget = 32, Story = true, Title = "Safe distance",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 460, MinCredits = 700, Requires = ["bitsy-battery"],
            Inputs = ["D0", "D1", "S0", "S1"], Outputs = ["BRAKE"],
            Spec = i => [N(i, 0, 2) < N(i, 2, 2)],
            Description = "Good news: we signed our first customer, and Bitsy now drives between real people with real coffee.\n\nThe front sensor reports the distance to whatever is ahead on D1 D0 (0 to 3), and the wheels report the speed on S1 S0 (0 to 3). BRAKE when the distance is less than the speed." },
        new() { Id = "bitsy-warn", Kind = LevelKind.Contract, Budget = 22, Story = true, Title = "Bump memory",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 520, MinCredits = 700, Requires = ["bitsy-brake", "m-hold"],
            Inputs = ["HIT", "RESET"], Outputs = ["WARN"],
            Sequence = Seq(["0100000010001000", "0000100000000110"], (i, s) => ([s == 1], i[1] ? 0 : i[0] ? 1 : s)),
            Description = "A customer says Bitsy nudged their desk while nobody was watching. They want to know when it happens.\n\nWhen HIT is 1, turn the WARN lamp on from the next tick and keep it on, even after the bump is over, until someone presses RESET. If both happen on the same tick, RESET wins." },
        new() { Id = "bitsy-parcels", Kind = LevelKind.Contract, Budget = 80, Story = true, Title = "Parcel slots",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 950, MinCredits = 1400, Requires = ["bitsy-warn", "m-count"],
            Inputs = ["LOAD", "DROP"], Outputs = ["FULL", "EMPTY"],
            Sequence = Seq(["1101100011101000", "0000110110010111"], (i, s) =>
                ([s == 3, s == 0], i[0] && !i[1] ? Math.Min(s + 1, 3) : i[1] && !i[0] ? Math.Max(s - 1, 0) : s)),
            Description = "Bitsy is going into production! One last job before the first hundred roll off the line.\n\nBitsy carries up to 3 parcels. Keep count: LOAD adds one and DROP takes one away. The count can't go above 3 or below 0, and if both happen on the same tick it stays the same. Light FULL at 3 parcels and EMPTY at 0. The count starts at 0." },

        // ---------- I/O jobs for the random contract board ----------
        new() { Id = "barcode", Kind = LevelKind.Contract, Budget = 20, Title = "Barcode check",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 420, MinCredits = 700, Requires = ["s-parity"],
            Inputs = [.. Pins("D", 4), "P"], Outputs = ["OK"],
            Spec = i => [Parity(N(i, 0, 4)) == i[4]],
            Description = "Our scanners read four data bits and a parity bit from every label.\n\nThe parity bit P makes the number of ones in D0 to D3 plus P even. Light OK when the label passes that check, so we can rescan the ones that don't." },
        new() { Id = "caps-lock", Kind = LevelKind.Contract, Budget = 24, Title = "Caps Lock lamp",
            Client = "Keyforge Boards", Contact = "Ada Okoro, keyboard firmware", Payout = 380, MinCredits = 250, Requires = ["i-edge", "m-toggle"],
            Inputs = ["KEY"], Outputs = ["LED"],
            Sequence = Seq(["0111000110011111000100"], (i, s) => ([Bit(s, 1)], (i[0] ? 1 : 0) | ((s >> 1) ^ (i[0] && !Bit(s, 0) ? 1 : 0)) << 1)),
            Description = "Every keyboard needs one.\n\nEach press of the KEY switches the LED: on the first press it comes on, on the next it goes off. Holding the key down counts as one press. The LED changes on the tick after the press and starts off." },
        new() { Id = "knob", Kind = LevelKind.Contract, Budget = 24, Title = "Volume knob direction",
            Client = "Rotor Instruments", Contact = "Hugo Feld, sensors", Payout = 440, MinCredits = 700, Requires = ["i-edge"],
            Inputs = ["A", "B"], Outputs = ["UP", "DOWN"],
            Sequence = Seq(["0110011001100110011001", "0011001100110110011000"],
                (i, s) => { bool rise = i[0] && s == 0; return ([rise && !i[1], rise && i[1]], i[0] ? 1 : 0); }),
            Description = "Our new knob has two contacts, A and B, that switch a little out of step as it turns.\n\nOn the tick A goes from 0 to 1, look at B. If B is 0 the knob turned up: pulse UP. If B is 1 it turned down: pulse DOWN. Each pulse lasts one tick." },
        new() { Id = "scoreboard", Kind = LevelKind.Contract, Budget = 80, Title = "Scoreboard digit",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 480, MinCredits = 700, Requires = ["o-seg"],
            Inputs = Pins("D", 4), Outputs = Segments,
            Spec = i => N(i, 0, 4) == 0 ? new bool[7] : Seg7(N(i, 0, 4)), Cases = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9],
            Description = "Our score shows on digit displays, and a score of 0042 looks silly.\n\nThis is the tens digit. Draw the digit D3 D2 D1 D0 (0 to 9) on the segments A to G, but leave every segment dark when it is 0." },
        new() { Id = "baud", Kind = LevelKind.Contract, Budget = 24, Title = "Baud divider",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 400, MinCredits = 250, Requires = ["m-count"],
            Inputs = ["EN"], Outputs = ["TICK"],
            Sequence = Seq(["1111111101111111111"], (i, s) => ([i[0] && s == 3], i[0] ? (s + 1) & 3 : s)),
            Description = "Our modems send slower than the clock runs, so they need a slower beat.\n\nCount the ticks where EN is 1. Every fourth one, make TICK 1 for that tick, then count from 0 again. While EN is 0, the count waits." },

        // Kestrel Kiosks: a two-person startup and its ticket kiosk, from the keypad to the I/O board.
        new() { Id = "kk-keypad", Kind = LevelKind.Contract, Budget = 30, Story = true, Title = "Keypad",
            Client = "Kestrel Kiosks", Contact = "Sol Ferreira, co-founder", Payout = 220, Requires = ["i-encode"],
            Inputs = [.. Pins("K", 4), "LOCK"], Outputs = ["C0", "C1", "KEY", "BEEP"],
            Spec = i => { int c = i[3] ? 3 : i[2] ? 2 : i[1] ? 1 : 0; bool any = i[..4].Any(b => b), on = any && !i[4]; return [on && Bit(c, 0), on && Bit(c, 1), on, any && i[4]]; },
            Description = "Hi! We're two people building ticket kiosks for train stations, and we need someone who knows hardware. First, the keypad.\n\nIt has four keys, K0 to K3. Send the number of the highest key that is down on C1 C0 and light KEY while one is down. While the station LOCKs the kiosk, the keys do nothing: KEY and C1 C0 stay 0, and any key press sounds a BEEP instead." },
        new() { Id = "kk-press", Kind = LevelKind.Contract, Budget = 40, Story = true, Title = "One press, one digit",
            Client = "Kestrel Kiosks", Contact = "Sol Ferreira, co-founder", Payout = 300, MinCredits = 250, Requires = ["kk-keypad", "i-debounce", "i-edge"],
            Inputs = ["KEY"], Outputs = ["DIGIT"],
            Sequence = Seq(["0101110111100001011110001101111"], (i, s) => ([Bit(s, 0) && !Bit(s, 2)], DebounceNext(i[0], s & 3) | (s & 1) << 2)),
            Description = "Testers at the station typed 1 and got 111. The keys bounce, and holding one down repeats it.\n\nClean up the KEY signal the way your debouncer does, and pulse DIGIT for one tick each time the clean signal goes from 0 to 1." },
        new() { Id = "kk-price", Kind = LevelKind.Contract, Budget = 90, Story = true, Title = "Price display",
            Client = "Kestrel Kiosks", Contact = "Sol Ferreira, co-founder", Payout = 420, MinCredits = 250, Requires = ["kk-press", "o-seg"],
            Inputs = [.. Pins("D", 4), "BLANK"], Outputs = Segments,
            Spec = i => { int v = N(i, 0, 4); return i[4] ? new bool[7] : v > 9 ? [false, false, false, false, false, false, true] : Seg7(v); },
            Description = "The keypad works! Now the price display.\n\nDraw the digit D3 D2 D1 D0 on the segments A to G. Prices only use 0 to 9: for 10 to 15, show a dash (only G). While BLANK is 1, every segment stays dark." },
        new() { Id = "kk-printer", Kind = LevelKind.Contract, Budget = 160, Story = true, Title = "Receipt printer",
            Client = "Kestrel Kiosks", Contact = "Sol Ferreira, co-founder", Payout = 650, MinCredits = 700, Requires = ["kk-price", "s-tx", "s-parity"],
            Inputs = ["SEND", .. Pins("D", 4)], Outputs = ["TX"],
            Sequence = Seq(["0100000000100000000010000000", .. Nums(4, 0, 6, 6, 1, 1, 9, 9, 9, 9, 9, 11, 11, 2, 2, 2, 4, 4, 4, 4, 4, 15, 0, 0, 3, 3, 3, 3, 3)],
                (i, s) =>
                {
                    int p = s & 7, d = s >> 3;
                    bool tx = p switch { 1 => false, >= 2 and <= 5 => Bit(d, p - 2), 6 => Parity(d), _ => true };
                    int next = i[0] ? 1 | N(i, 1, 4) << 3 : p is >= 1 and <= 5 ? (p + 1) | d << 3 : 0;
                    return ([tx], next);
                }),
            Description = "Customers want receipts. The printer listens on a serial line, and it's picky: it wants a parity bit.\n\nThe line TX rests at 1. On the tick after a SEND pulse, send a start bit (0), then D0, D1, D2 and D3 as they were on the SEND tick, then a parity bit that makes the number of ones in the data plus parity even. Then back to 1." },
        new() { Id = "kk-card", Kind = LevelKind.Contract, Budget = 40, Story = true, Title = "Card reader",
            Client = "Kestrel Kiosks", Contact = "Sol Ferreira, co-founder", Payout = 700, MinCredits = 700, Requires = ["kk-printer", "p-irq"],
            Inputs = ["CARD", "ACK"], Outputs = ["INT", "LED"],
            Sequence = Seq(["0011111000001111110000", "0000010001000000100110"],
                (i, s) => ([Bit(s, 0), i[0]], ((i[0] != Bit(s, 1)) || (Bit(s, 0) && !i[1]) ? 1 : 0) | (i[0] ? 2 : 0))),
            Description = "Our kiosk's processor is busy drawing menus, so it can't keep checking the card slot.\n\nCARD is 1 while a card is in the slot. When a card goes in or comes out, raise INT from the next tick, and keep it up until the processor answers with ACK. A change on the same tick as ACK still raises INT. The LED by the slot is lit while a card is in." },
        new() { Id = "kk-board", Kind = LevelKind.Contract, Budget = 100, Story = true, Finale = true, Title = "Kiosk I/O board",
            Client = "Kestrel Kiosks", Contact = "Sol Ferreira, co-founder", Payout = 1500, MinCredits = 1400, Requires = ["kk-card", "p-port", "p-dec"],
            Inputs = ["A0", "A1", "WR", .. Pins("D", 4)], Outputs = [.. Pins("Q", 4), "PRINT", "LAMP"],
            Sequence = Seq([.. Nums(2, 0, 0, 1, 3, 3, 2, 0, 1, 0, 3, 1, 2, 3, 0), "01111110111011", .. Nums(4, 5, 5, 9, 1, 0, 7, 12, 3, 4, 0, 6, 15, 1, 2)],
                (i, s) =>
                {
                    int a = N(i, 0, 2);
                    bool wr = i[2];
                    return ([.. Bools(s, 4), wr && a == 1, Bit(s, 4)], (wr && a == 0 ? N(i, 3, 4) : s & 15) | (wr && a == 3 ? (i[3] ? 16 : 0) : s & 16));
                }),
            Description = "The last piece: the board that connects our processor to everything you built. The processor writes to ports with A1 A0, WR and the data D0 to D3.\n\nPort 0 is the price display: a write stores D0 to D3 and shows them on Q0 to Q3 from the next tick. Port 1 is the printer: while the processor writes to it, PRINT is 1 right away. Port 3 is the service lamp: a write stores D0 and shows it on LAMP from the next tick. Port 2 belongs to the card reader; writes to it change nothing here." },

        new() { Id = "sandbox", Kind = LevelKind.Sandbox, Title = "Sandbox",
            Inputs = ["IN0", "IN1", "IN2", "IN3"], Outputs = ["OUT0", "OUT1", "OUT2", "OUT3"],
            Description = "Free build with every chip you've unlocked. No tests: click inputs to toggle them and watch the signals flow." },
    ];

    public static int InCount(Node n) => n.Type switch
    {
        "IN" => 0,
        "OUT" => 1,
        _ => Chips[n.Type].Inputs.Length,
    };

    public static int OutCount(Node n) => n.Type switch
    {
        "IN" => 1,
        "OUT" => 0,
        _ => Chips[n.Type].Outputs.Length,
    };

    /// <summary>Parts the player may use in a level: NAND plus everything unlocked by other solved levels.</summary>
    public static List<string> Available(Level level, ISet<string> completed)
    {
        var list = new List<string> { "NAND" };
        // Memory parts come with the memory chapter and are then usable in the clocked chapters, contracts, the
        // sandbox and the workshop (not in the basics lessons).
        bool memory = Career.TutorialDone(completed) &&
            (level.Kind == LevelKind.Lesson && Career.ClockedChapters.Contains(level.Chapter) || level.Kind is LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop);
        if (memory) list.Add("REG");
        // Buses: where chips with bus pins get built and tried out, and on any level with bus terminals.
        if (level.HasBuses || Career.TutorialDone(completed) && level.Kind is LevelKind.Sandbox or LevelKind.Workshop)
            list.AddRange(["SPLIT4", "JOIN4"]);
        // A steady 1 after the basics: free-running counters in the I/O chapters need one.
        if (Career.TutorialDone(completed)) list.Add("HIGH");
        // The bare clock signal, for latches built from gates: only where loops are allowed.
        if (memory && (level.IsSequential || level.IsSandbox)) list.Add("CLK");
        foreach (var l in Levels)
            if (l.Unlocks is { } u && completed.Contains(l.Id) && u != level.Unlocks)
                list.Add(u);
        if (!memory) list.RemoveAll(p => Chips[p].IsStateful);
        return list;
    }

    public static CircuitData NewCircuit(Level level)
    {
        var c = new CircuitData();
        double inTop = 48, outTop = 48 + (level.Inputs.Length - level.Outputs.Length) * 36;
        for (int i = 0; i < level.Inputs.Length; i++) c.Add("IN", 0, inTop + i * 72, i);
        for (int i = 0; i < level.Outputs.Length; i++) c.Add("OUT", 528, Math.Max(48, outTop) + i * 72, i);
        return c;
    }

    /// <summary>Checks that a saved circuit still matches the level definition.</summary>
    public static bool IsValid(CircuitData c, Level level)
    {
        if (c.Nodes.Any(n => !n.IsIO && !Chips.ContainsKey(n.Type))) return false;
        var ins = c.Nodes.Where(n => n.Type == "IN").Select(n => n.Index).Order().ToList();
        var outs = c.Nodes.Where(n => n.Type == "OUT").Select(n => n.Index).Order().ToList();
        return ins.SequenceEqual(Enumerable.Range(0, level.Inputs.Length))
            && outs.SequenceEqual(Enumerable.Range(0, level.Outputs.Length));
    }
}
