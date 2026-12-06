namespace ByteIO.Sim;

/// <summary>A multiple-choice question; <see cref="Why"/> is shown once it's answered correctly.</summary>
public sealed record QuizQuestion(string Question, string[] Answers, int Correct, string Why);

/// <summary>
/// The guide shown before a tutorial lesson: how the idea works, some tips, then a short quiz.
/// </summary>
/// <param name="Heading">The idea in a few words.</param>
/// <param name="Explain">Paragraphs explaining how it works.</param>
/// <param name="Reference">A part whose truth table helps, shown next to the lesson's own table.</param>
public sealed record LessonGuide(string Heading, string[] Explain, string[] Tips, QuizQuestion[] Quiz, string? Reference = null);

public static class LessonGuides
{
    public static LessonGuide? For(string levelId) => All.TryGetValue(levelId, out var g) ? g : null;

    static QuizQuestion Q(string question, string[] answers, int correct, string why) => new(question, answers, correct, why);

    static readonly Dictionary<string, LessonGuide> All = new()
    {
        ["not"] = new("One gate to start from",
            [
                "Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on).",
                "You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1.",
                "A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them.",
            ],
            [
                "Drag from one pin to another to draw a wire. One output can feed as many inputs as you like.",
                "Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up.",
                "Feed the same signal into both of the NAND's inputs.",
            ],
            [
                Q("A NAND gets A = 1 and B = 1. What does it output?", ["0", "1"], 0,
                    "NAND outputs 0 only when both inputs are 1, and that's this case."),
                Q("You wire A into both inputs of a NAND. What comes out when A is 0?", ["0", "1"], 1,
                    "NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."),
            ],
            Reference: "NAND"),

        ["and"] = new("Undoing the NOT in NAND",
            [
                "AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\".",
                "NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND.",
            ],
            [
                "NOT is in your parts bar now: it's the circuit you just built, packed into one part.",
                "Two parts are enough.",
                "Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement.",
            ],
            [
                Q("A NAND outputs 0. What are its inputs?", ["Both 0", "Exactly one of them is 1", "Both 1"], 2,
                    "NAND only outputs 0 when both inputs are 1."),
                Q("What do you get when you put a NOT after a NAND?", ["OR", "AND", "NAND again"], 1,
                    "NAND is AND flipped. Flipping it again gives AND back."),
            ],
            Reference: "NAND"),

        ["or"] = new("At least one",
            [
                "OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0.",
                "A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0.",
                "A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND.",
            ],
            [
                "Put a NOT on each input, then feed both into one NAND.",
                "Check all four input combinations with the switches before you run the tests.",
            ],
            [
                Q("A = 0 and B = 1. What does OR output?", ["0", "1"], 1,
                    "OR needs only one of its inputs to be 1."),
                Q("Which of these is the same as A OR B?", ["NAND(NOT A, NOT B)", "NOT(NAND(A, B))", "NAND(A, B)"], 0,
                    "The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."),
            ]),

        ["nor"] = new("Not OR",
            [
                "NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0.",
                "Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates.",
            ],
            [
                "You have OR and NOT now. What's the quickest way to flip OR's answer?",
                "From NANDs only it takes four gates: three for the OR and one more to flip it.",
            ],
            [
                Q("A = 1 and B = 0. What does NOR output?", ["0", "1"], 0,
                    "Any 1 on the inputs makes OR give 1, so NOR gives 0."),
                Q("For how many of the four input combinations does NOR output 1?", ["One", "Two", "Three"], 0,
                    "Only for A = 0, B = 0."),
            ]),

        ["xor"] = new("Different or the same?",
            [
                "XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same.",
                "It's OR without the \"both\" case: (A OR B) AND NOT (A AND B).",
                "XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR.",
            ],
            [
                "One way: feed A and B into an OR and into a NAND, then AND the two results together.",
                "From NANDs only it takes just four gates: share the first NAND's output with two of the others.",
            ],
            [
                Q("A = 1 and B = 1. What does XOR output?", ["0", "1"], 0,
                    "The inputs are the same, so XOR gives 0."),
                Q("Which of these is A XOR B?", ["(A OR B) AND (A NAND B)", "(A AND B) OR (A NAND B)", "NOT (A OR B)"], 0,
                    "OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."),
            ]),

        ["xnor"] = new("An equality check",
            [
                "XNOR is XOR flipped: it outputs 1 when A and B are the same.",
                "That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon.",
            ],
            [
                "You have XOR and NOT.",
                "From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT.",
            ],
            [
                Q("A = 0 and B = 0. What does XNOR output?", ["0", "1"], 1,
                    "Both are 0, so they're equal and XNOR gives 1."),
                Q("XNOR(A, B) is 1. What do you know?", ["A and B are both 1", "A and B are equal", "A and B are different"], 1,
                    "XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."),
            ]),

        ["half"] = new("Adding two bits",
            [
                "Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary).",
                "So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column.",
                "Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are.",
            ],
            [
                "This chip has two outputs, and each one gets its own gate.",
                "SUM behaves like a gate you already know. So does CARRY.",
            ],
            [
                Q("What is 1 + 1 in binary?", ["2", "10", "11"], 1,
                    "Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."),
                Q("Which gate gives a half adder's CARRY?", ["XOR", "AND", "OR"], 1,
                    "CARRY is 1 only when both bits are 1: that's AND."),
            ]),

        ["full"] = new("Carrying the one",
            [
                "When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN).",
                "The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column.",
                "Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder.",
            ],
            [
                "First add A and B with one half adder. Then add CIN to that sum with a second half adder.",
                "There's a carry out if either half adder carried. They can never both carry, so one OR joins them.",
            ],
            [
                Q("A = 1, B = 1 and CIN = 1. What are SUM and COUT?", ["SUM 1, COUT 1", "SUM 0, COUT 1", "SUM 1, COUT 0"], 0,
                    "1 + 1 + 1 = 3, which is 11 in binary."),
                Q("In a chain of full adders, where does COUT go?", ["Into the next column's CIN", "Back into its own A", "Into its own SUM"], 0,
                    "The carry moves one column to the left, just like on paper."),
            ]),

        ["mux"] = new("A switch for signals",
            [
                "A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through.",
                "Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets.",
                "Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out.",
            ],
            [
                "A AND (NOT SEL) is A when SEL is 0, and 0 otherwise.",
                "B AND SEL is B when SEL is 1, and 0 otherwise.",
                "OR the two together.",
            ],
            [
                Q("SEL = 1, A = 0 and B = 1. What does OUT show?", ["0", "1"], 1,
                    "SEL = 1 picks B, and B is 1."),
                Q("What does A AND (NOT SEL) give when SEL is 1?", ["Always 0", "A", "NOT A"], 0,
                    "NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."),
            ]),

        ["add2"] = new("Adding real numbers",
            [
                "Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2).",
                "Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2.",
                "The biggest possible sum is 3 + 3 = 6, which is 110 in binary.",
            ],
            [
                "Nothing carries into the low column, so a half adder is enough there.",
                "The high column adds A1, B1 and the low column's carry: a job for a full adder.",
                "The high column's COUT is S2.",
            ],
            [
                Q("What is 2 + 3 as a three-bit binary number?", ["101", "110", "011"], 0,
                    "2 + 3 = 5 = 4 + 1, which is 101."),
                Q("The low column carries a 1. Where does it go?", ["Into the high column's CIN", "Straight to S2", "Nowhere, it's dropped"], 0,
                    "It's added into the next column, just like carrying on paper."),
            ]),

        ["eq3"] = new("Comparing numbers",
            [
                "Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2.",
                "You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes.",
                "This is the last lesson of the basics. Finish it and the contract board opens: real clients who pay up front.",
            ],
            [
                "Three XNORs, one per pair of bits.",
                "Two ANDs combine three results: (x AND y) AND z.",
                "Watch the wiring: A0 pairs with B0, not with A1.",
            ],
            [
                Q("A = 101 and B = 100. Which bit is different?", ["Bit 0 (the lowest)", "Bit 1", "Bit 2"], 0,
                    "The rightmost bits are 1 and 0. The other two pairs match."),
                Q("Which gate tells you whether two bits are equal?", ["XOR", "XNOR", "NAND"], 1,
                    "XNOR is 1 when the bits match."),
            ]),

        ["m-delay"] = new("Circuits that remember",
            [
                "So far every output followed the inputs instantly. To count, store or animate anything, a circuit needs memory.",
                "Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then every memory part stores what's on its input.",
                "A REG (register) holds one bit. Its Q output shows what its D input was on the previous tick. Use Step on the board to move the clock one tick at a time, and the timing diagram to see every tick of the test.",
            ],
            [
                "One REG does the whole job: IN into D, Q out to OUT.",
                "Memory starts at 0, so OUT is 0 on the very first tick.",
                "Feeling brave? Use CLK and NAND gates wired in loops instead of the REG. Double-click a REG to see how it's done.",
            ],
            [
                Q("IN was 1 on the last tick and is 0 now. What does a REG wired to IN show on Q right now?", ["0", "1"], 1,
                    "Q shows what D was one tick ago."),
                Q("When does a REG store a new value?", ["Whenever its input changes", "On every clock tick", "Only when the tests start"], 1,
                    "Memory parts only store on a tick, so the logic has time to settle first."),
            ]),

        ["m-toggle"] = new("Feedback",
            [
                "A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one.",
                "TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0.",
                "Ask yourself: given the current value Q and the input T, what should the next value be?",
            ],
            [
                "The next Q is Q when T is 0, and NOT Q when T is 1.",
                "That's a gate you know: Q XOR T.",
                "Wire the REG's own q output back into that gate.",
            ],
            [
                Q("Q is 1 and T is 1. What is Q after the tick?", ["0", "1"], 0,
                    "T = 1 flips it."),
                Q("Which gate flips a bit only when its other input is 1?", ["AND", "XOR", "OR"], 1,
                    "X XOR 0 = X, and X XOR 1 = NOT X."),
            ]),

        ["m-hold"] = new("Load or keep",
            [
                "Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new.",
                "When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself.",
                "So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built.",
            ],
            [
                "A MUX with LOAD on its SEL input.",
                "When LOAD is 0, pass the REG's own Q. When it's 1, pass D.",
                "Mind the MUX's pin order: A is picked when SEL is 0.",
            ],
            [
                Q("LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?", ["0", "1"], 0,
                    "LOAD is 0, so it keeps the 0."),
                Q("What goes into the MUX's A input (picked when SEL is 0)?", ["D", "The REG's own Q", "LOAD"], 1,
                    "When LOAD is 0 the register keeps its value, so its own output is fed back in."),
            ]),

        ["m-count"] = new("Counting ticks",
            [
                "A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0.",
                "On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does.",
                "Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0.",
            ],
            [
                "Two REGs: one for Q0 and one for Q1.",
                "One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1.",
                "A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around.",
            ],
            [
                Q("The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?", ["0", "4", "3"], 0,
                    "Two bits can't hold 4, so the count wraps around to 0."),
                Q("When does Q1 change?", ["On every tick", "When Q0 and EN are both 1", "When EN is 0"], 1,
                    "That's exactly when bit 0 carries."),
            ]),

        // ---------- Input: buttons and keyboards ----------
        ["i-edge"] = new("The moment of a press",
            [
                "A button wired to an input reads 1 for as long as a finger holds it down, which can be dozens of ticks. Most of the time the computer only cares about the moment it went down: one press, one action.",
                "That moment is a rising edge: the input is 1 now and was 0 on the tick before. Remember the last tick's value in a REG and compare.",
                "Finish this lesson and the circuit becomes a part, EDGE, for every job that reacts to a press.",
            ],
            [
                "A REG fed from IN shows on Q what IN was on the last tick.",
                "\"1 now and 0 before\" is one AND and one NOT.",
                "Step the clock by hand and watch RISE flash for a single tick.",
            ],
            [
                Q("IN reads 0, 1, 1, 1 on four ticks. How many times is RISE 1?", ["Once", "Three times", "Never"], 0,
                    "Only on the tick IN changes from 0 to 1. Holding it doesn't count again."),
                Q("What does the REG need to remember?", ["How long IN has been 1", "What IN was on the last tick", "How many presses there were"], 1,
                    "Comparing now with one tick ago is all an edge needs."),
            ]),

        ["i-debounce"] = new("Contacts that bounce",
            [
                "Inside a button, two bits of metal touch. They don't touch cleanly: for a moment they bounce, and the input reads 1, 0, 1, 0 before it settles. A computer fast enough to see that would count one press as several.",
                "A debouncer waits until the input has stopped changing. Here that means two ticks in a row with the same value. Only then does OUT follow it. A single flicker never reaches OUT.",
                "Real debouncers wait a few milliseconds, which is many thousands of ticks, but the idea is exactly the same.",
            ],
            [
                "You need two memories: what IN was on the last tick, and OUT itself.",
                "IN agrees with its last value when XNOR of the two is 1.",
                "HOLD stores D only on ticks where LOAD is 1. That's what OUT needs.",
            ],
            [
                Q("OUT is 0. IN reads 1, then 0, then 1. Does OUT change?", ["Yes, to 1", "No, it stays 0"], 1,
                    "IN never reads the same on two ticks in a row, so it's still bouncing."),
                Q("IN reads 1 on two ticks in a row. When does OUT show 1?", ["On the second of those ticks", "On the tick after", "Two ticks after"], 1,
                    "OUT is stored in memory, so it shows the new value from the next tick."),
            ],
            Reference: "XNOR"),

        ["i-encode"] = new("From keys to a number",
            [
                "Four keys could each get their own wire into the processor, but a keyboard has a hundred keys. Instead an encoder turns \"which key\" into a number: four keys fit in two bits.",
                "When two keys are down at once, something has to win. A priority encoder lets the highest-numbered key win.",
                "ANY tells the computer whether to look at the number at all: with no key down, C1 C0 is 0, just as it is for K0.",
            ],
            [
                "C1 is 1 for keys 2 and 3.",
                "C0 is 1 for key 3, and for key 1 only when key 2 isn't down.",
                "ANY is an OR of all four keys.",
            ],
            [
                Q("K1 and K2 are both down. What is C1 C0?", ["01", "10", "11"], 1,
                    "Key 2 is the higher one, and 2 is 10 in binary."),
                Q("Why does the encoder need ANY?", ["To tell key 0 from no key at all", "To count the keys", "To speed it up"], 0,
                    "Both give C1 C0 = 00, so ANY is the only way to tell them apart."),
            ],
            Reference: "OR"),

        ["i-scan"] = new("Scanning a keyboard",
            [
                "Eight keys would need eight wires. A keyboard matrix needs only six: the keys sit where 4 row wires cross 2 column wires, and a key joins its row and column when it's down.",
                "To find out which key is down, power one row at a time and see which column lights up. A key that shows up on COL1 while ROW2 is powered must be the key in row 2, column 1.",
                "This is called scanning, and every keyboard does it many times a second. A counter picks the row, a decoder turns the row number into one powered row wire.",
                "The test only feeds a column a 1 while the row of a pressed key is powered, just as a real keyboard would.",
            ],
            [
                "COUNT2 with EN tied to HIGH counts 0, 1, 2, 3 and round again on its own.",
                "ROW2 is 1 when the count is 2: Q1 AND NOT Q0.",
                "K2 K1 is simply the count. K0 is COL1.",
            ],
            [
                Q("ROW3 is powered and COL0 lights up. Which key is down?", ["Key 3", "Key 6", "Key 7"], 1,
                    "Row 3, column 0: 3 × 2 + 0 = 6."),
                Q("How many wires does a 16 × 8 matrix need for 128 keys?", ["24", "128", "16"], 0,
                    "16 rows plus 8 columns. That's why keyboards scan."),
            ]),

        // ---------- Output: lamps and displays ----------
        ["o-pwm"] = new("Dimming by blinking",
            [
                "A digital output is either on or off. To dim an LED, switch it on and off faster than the eye can follow: on for half the time looks half as bright.",
                "This is pulse-width modulation, PWM. A counter runs round and round, and the LED is on while the count is below the brightness level.",
                "The same trick drives motors, speakers and the backlight of the screen you're reading.",
            ],
            [
                "COUNT2 with EN tied to HIGH gives the count.",
                "Count < L when L1 is 1 and the count's high bit is 0, or when the high bits are equal, L0 is 1 and the count's low bit is 0.",
            ],
            [
                Q("The brightness is 2. On how many of every 4 ticks is the LED on?", ["1", "2", "3"], 1,
                    "Counts 0 and 1 are below 2."),
                Q("Why does brightness 3 never light the LED on every tick?", ["The count can be 3, and 3 is not less than 3", "The counter skips 3", "LEDs need a rest"], 0,
                    "With 2 bits, full brightness would need a level of 4."),
            ]),

        ["o-seg"] = new("Seven bars make a digit",
            [
                "The digits on clocks, ovens and pumps are built from seven bars, named A to G: A along the top, then clockwise B, C, D, E and F, and G across the middle.",
                "A decoder takes a 4-bit number and lights the right bars: 8 lights all seven, 1 only B and C.",
                "Four bits can count to 15, but there are only ten digits. The rows for 10 to 15 are never tested, so you may pick whatever is simplest for them. That's why D3 alone tells 8 and 9 apart from the rest: no other digit has it.",
                "Each segment is its own truth table over D0 to D3. Look at the lesson's table one column at a time.",
            ],
            [
                "Build one segment at a time and check its column in the table.",
                "Segments that are on for most digits are easier to build as \"NOT one of the few where it's off\". Segment C is only off for 2.",
                "A segment that is on for 8 and 9 can simply OR in D3.",
                "A MUX tree always works: a MUX on one bit splits a table into two smaller ones.",
            ],
            [
                Q("Which segments light up for 1?", ["B and C", "E and F", "A and D"], 0,
                    "1 is drawn with the two bars on the right."),
                Q("Which digit lights all segments except G?", ["8", "0", "6"], 1,
                    "0 is a ring: every bar except the middle one."),
            ],
            Reference: "MUX"),

        ["o-mux"] = new("Taking turns",
            [
                "A display with four digits would need 28 segment wires. Instead the digits share one set: the controller switches on one digit at a time and puts that digit's segments on the shared wires.",
                "It switches so fast that every digit looks lit all the time. This is called multiplexing.",
                "Here there are two digits. DIG0 and DIG1 switch the digits on, and the segments show X while DIG0 is on and Y while DIG1 is on.",
            ],
            [
                "TOGGLE with T tied to HIGH flips on every tick.",
                "Four MUXes pick X or Y, and your SEG7 draws whichever was picked.",
            ],
            [
                Q("How many digits are lit at any one moment?", ["One", "Both"], 0,
                    "Only one, but the switching is too fast to see."),
                Q("A display has 8 digits sharing one set of segments. How long is each digit lit?", ["All the time", "Half the time", "An eighth of the time"], 2,
                    "They take turns, so each gets one slot in eight."),
            ]),

        // ---------- Serial: one wire, one bit at a time ----------
        ["s-parity"] = new("Catching a flipped bit",
            [
                "Wires are noisy. Now and then a bit flips on the way. A parity bit adds one extra bit to every message so the receiver can notice.",
                "With even parity, the sender picks the extra bit so the total number of ones is even. If one bit flips on the way, the count turns odd and the receiver knows something went wrong.",
                "XOR of all the bits is 1 exactly when an odd number of them are 1.",
            ],
            [
                "Three XORs are enough.",
            ],
            [
                Q("The data is 1011. What is P?", ["0", "1"], 1,
                    "Three ones is odd, so P = 1 makes it four."),
                Q("Two bits flip on the way. Does parity notice?", ["Yes", "No"], 1,
                    "Two flips keep the count even. Parity only catches an odd number of flips."),
            ],
            Reference: "XOR"),

        ["s-sipo"] = new("Collecting bits",
            [
                "A serial line sends one bit per tick down a single wire. To use the data, the receiver collects the bits until it has a whole number.",
                "A shift register does that: a row of REGs, each passing its bit to the next on every tick. The newest bit is in Q0 and the oldest in Q3.",
                "\"Serial in, parallel out\": one wire in, four wires out.",
            ],
            [
                "Four REGs in a row: IN into the first, each Q into the next D.",
            ],
            [
                Q("IN reads 1, 0, 0, 0 on four ticks. Where is that 1 after the fourth tick?", ["Q0", "Q3", "It's gone"], 1,
                    "It moved up one place every tick: Q0, Q1, Q2, then Q3."),
                Q("How many ticks does it take to collect 4 bits?", ["1", "4", "8"], 1,
                    "One bit arrives per tick."),
            ]),

        ["s-piso"] = new("Sending bits one by one",
            [
                "The sender does the opposite: it loads four bits at once, then pushes them out one per tick.",
                "On a LOAD tick each REG takes its D input. On every other tick each REG takes the bit from the REG above it, so the bits move down toward OUT and the lowest bit leaves first.",
                "The top REG has nothing above it, so a 0 moves in. After four ticks the register is empty.",
            ],
            [
                "In front of each REG, a MUX with SEL = LOAD picks between shifting (A) and loading (B).",
                "An input with nothing wired to it reads 0.",
            ],
            [
                Q("You load 1100 (D3 to D0). What comes out on the next four ticks?", ["0, 0, 1, 1", "1, 1, 0, 0", "1, 0, 1, 0"], 0,
                    "D0 comes out first, then D1, D2 and D3."),
                Q("What does OUT show after all four bits are out?", ["0", "1", "The last bit again"], 0,
                    "Zeros shifted in behind the data."),
            ],
            Reference: "MUX"),

        ["s-tx"] = new("A UART frame",
            [
                "A UART (universal asynchronous receiver-transmitter) is the oldest trick in serial: printers, modems, GPS modules and debug ports all speak it.",
                "The line rests at 1. To send, the transmitter pulls it to 0 for one tick, the start bit, so the receiver knows data is coming. Then it sends the data bits, lowest first, and finally returns to 1, the stop bit.",
                "Your PISO4 shifts zeros in behind the data, but the line must rest at 1. Store the data inverted and invert the line back: those zeros then come out as ones.",
            ],
            [
                "A REG remembers SEND, so on the next tick you know to send the start bit.",
                "The line is 0 for the start bit OR for an inverted data bit that is 1: that's a NOR.",
                "PISO4's OUT changes on the tick after LOAD, one tick too early. A REG after it delays it by one.",
            ],
            [
                Q("What does the line look like while nothing is being sent?", ["0", "1"], 1,
                    "It rests at 1, so a start bit (0) stands out."),
                Q("You send the number 6 (0110). What goes down the line, start to stop?", ["0, 0, 1, 1, 0, 1", "0, 0, 1, 1, 0, 0", "1, 0, 1, 1, 0, 1"], 0,
                    "Start 0, then D0 = 0, D1 = 1, D2 = 1, D3 = 0, then the stop bit 1."),
            ]),

        ["s-rx"] = new("Listening on the line",
            [
                "The receiver watches the resting line. When it drops to 0, that's a start bit, and the next four ticks bring the data bits.",
                "While a frame is coming in, the receiver is busy and must not mistake a 0 data bit for a new start bit. A busy flag and a counter keep track.",
                "When the last data bit arrives, copy all four into HOLDs and raise READY so the processor knows a new number is waiting.",
            ],
            [
                "busy goes to 1 on a 0 while idle, and back to 0 on the last data bit.",
                "COUNT2 with EN = busy counts the data bits: the last one comes when the count is 3.",
                "On that tick, your shift register holds the first three bits and RX itself is the fourth.",
                "READY is just the \"last bit\" signal stored in a REG for one tick.",
            ],
            [
                Q("The line is idle and reads 0. What is that?", ["A data bit", "A start bit", "The stop bit"], 1,
                    "An idle line rests at 1, so a 0 can only start a frame."),
                Q("During a frame, a data bit is 0. Should that start a new frame?", ["Yes", "No"], 1,
                    "That's why the receiver needs to know it's busy."),
            ]),

        // ---------- Ports and interrupts ----------
        ["p-dec"] = new("Picking a device",
            [
                "A processor shares one set of wires with all its devices. It picks the one it means with an address, and each device only listens when its own address comes up.",
                "A decoder turns the address into one wire per device. Each output is 1 for exactly one address, and only while EN says the processor is actually talking.",
                "Your DEC2 is the same chip ByteMemory uses to pick a memory cell, so it fits on the same boards.",
            ],
            [
                "Y2 is A1 AND NOT A0 AND EN.",
                "Two NOTs and a pair of ANDs per output are enough.",
            ],
            [
                Q("A1 A0 = 11 and EN = 1. Which output is 1?", ["Y1", "Y3", "Y0"], 1,
                    "11 in binary is 3."),
                Q("EN = 0 and A1 A0 = 10. Which outputs are 1?", ["Y2", "None", "All of them"], 1,
                    "Without EN, nobody is being addressed."),
            ],
            Reference: "AND"),

        ["p-port"] = new("An output port",
            [
                "When a processor runs an OUT instruction, it puts a port address on the address wires, the value on the data wires, and raises WR (write) for one tick.",
                "The device at that port stores the value in a latch and keeps showing it, long after the processor has moved on. Every other device ignores the write.",
                "This is how your ByteCPU's OUT instruction would light lamps or a digit display.",
            ],
            [
                "DEC2 with EN = WR gives a write signal for each port.",
                "Four HOLDs load D0 to D3 when port 2's line is 1.",
            ],
            [
                Q("The processor writes to port 1. What happens to Q?", ["It takes the new value", "It keeps its value"], 1,
                    "Port 1 belongs to another device."),
                Q("Why does the port need memory?", ["The data is only on the wires for one tick", "To slow the processor down", "It doesn't"], 0,
                    "The processor moves on right away, but the lamps must stay lit."),
            ]),

        ["p-irq"] = new("Polling or interrupts",
            [
                "A processor can find out about a key press in two ways. Polling: check the keyboard over and over, every few instructions. Easy, but most checks find nothing and waste time.",
                "Interrupts: the device raises a request line, and the processor drops what it's doing to serve it. No time is wasted on empty checks.",
                "A request can be a short pulse, gone before the processor looks. So an interrupt flag catches the rising edge of REQ and holds it until the processor says ACK: \"seen it\".",
            ],
            [
                "Your EDGE part spots the rising edge.",
                "The flag is a REG: next = edge OR (flag AND NOT ACK).",
                "Putting the edge first in the OR makes a new request beat ACK.",
            ],
            [
                Q("A processor checks a button 1000 times a second, and it's pressed once a minute. Which approach wastes more time?", ["Polling", "Interrupts"], 0,
                    "Almost every one of those checks finds nothing."),
                Q("REQ pulses for one tick while the processor is busy. Is the request lost?", ["Yes", "No, the flag holds it"], 1,
                    "That's the whole point of the flag."),
            ]),

        ["p-pic"] = new("Who goes first?",
            [
                "A computer has many devices but its processor has one interrupt line. An interrupt controller collects all the requests, decides which one to serve first, and tells the processor which device it was: the vector.",
                "Masks let the processor ignore a device for a while, for example during a task that mustn't be interrupted. A masked flag stays set and counts again once its mask is back.",
                "When the processor answers with ACK, only the device it was told about is cleared. The other one keeps waiting its turn.",
            ],
            [
                "Two IRQ parts hold the flags.",
                "A flag counts when it's set AND its mask is 1.",
                "VEC is 1 when device 1 counts and device 0 doesn't.",
                "Each IRQ's ACK is the processor's ACK AND \"VEC points at me\". A loop through an IRQ's memory is fine.",
            ],
            [
                Q("Both devices request and both masks are 1. What is VEC?", ["0", "1"], 0,
                    "Device 0 goes first."),
                Q("Device 1's flag is set, but M1 is 0. What is INT?", ["0", "1"], 0,
                    "A masked flag doesn't count until its mask is 1 again."),
            ]),
    };
}
