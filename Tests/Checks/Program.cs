// ByteIO checks: every lesson and job can be solved with what the player has at that point, and every
// text the player reads has a German translation.
//
//   dotnet run --project Tests/Checks
//
// For each level it wires a reference solution (from the parts the player has unlocked by then, or the
// built-in part itself) and runs it through the game's own simulator and tests. Combinational jobs from
// the shared contract pool get a MUX tree built from their spec. Exit code 0 when everything passes.
using ByteIO.Sim;

int fails = 0;
Level L(string id) => Library.Levels.First(l => l.Id == id);
void Expect(bool ok, string what) { Console.WriteLine($"  {what}: {(ok ? "PASS" : "FAIL")}"); if (!ok) fails++; }

// Board helper: named nodes, wires by (node, pin name).
CircuitData board = null; Level level = null; Dictionary<string, Node> parts = null;
void New(string id) => Use(L(id));
void Use(Level l) { level = l; board = Library.NewCircuit(level); foreach (var o in board.Nodes.Where(n => n.Type == "OUT")) o.X = 1180; parts = new(); }
int In(string name) => board.Nodes.First(n => n.Type == "IN" && level.Inputs[n.Index] == name).Id;
int Out(string name) => board.Nodes.First(n => n.Type == "OUT" && level.Outputs[n.Index] == name).Id;
void Part(string key, string type) { int k = parts.Count; parts[key] = board.Add(type, 264 + (k % 4) * 216, 24 + (k / 4) * 216); }
int OutPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Outputs, pin);
int InPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Inputs, pin);
// from: "IN:A0" or "key.PIN"; to: "OUT:S0" or "key.PIN"
void W(string from, string to)
{
    int fn, fp, tn, tp;
    if (from.StartsWith("IN:")) { fn = In(from[3..]); fp = 0; }
    else { var (k, p) = Split(from); fn = parts[k].Id; fp = OutPin(parts[k].Type, p); }
    if (to.StartsWith("OUT:")) { tn = Out(to[4..]); tp = 0; }
    else { var (k, p) = Split(to); tn = parts[k].Id; tp = InPin(parts[k].Type, p); }
    if (fp < 0 || tp < 0) throw new Exception($"bad pin {from} -> {to}");
    board.Wires.Add(new Wire { FromNode = fn, FromPin = fp, ToNode = tn, ToPin = tp });
}
(string, string) Split(string s) { int i = s.LastIndexOf('.'); return (s[..i], s[(i + 1)..]); }

// Runs the board through the level's tests the way the game does.
bool Passes()
{
    if (level.Sequence is { } seq)
    {
        IReadOnlyDictionary<int, int> state = new Dictionary<int, int>();
        for (int t = 0; t < seq.Ticks; t++)
        {
            var ev = new Evaluator(board, level, state);
            var got = ev.Run(seq.Inputs[t], evaluateAll: true);
            if (ev.HasCycle || !seq.Expected[t].AsSpan().SequenceEqual(got))
            {
                Console.WriteLine($"  tick {t}: want {string.Concat(seq.Expected[t].Select(b => b ? 1 : 0))} got {string.Concat(got.Select(b => b ? 1 : 0))}{(ev.HasCycle ? " (cycle)" : "")}");
                return false;
            }
            state = ev.NextState();
        }
        return true;
    }
    var e = new Evaluator(board, level);
    return level.TestRows().All(r => level.Spec(r).AsSpan().SequenceEqual(e.Run(r))) && !e.HasCycle;
}

// What the player has finished when they reach a level: the basics, every chapter a lesson's chapter builds
// on, the earlier lessons of its own chapter, and for a contract all of that for whatever it requires.
HashSet<string> DoneBefore(Level l)
{
    var done = new HashSet<string>(Career.Lessons.Where(x => x.Chapter == "Basics").Select(x => x.Id));
    void Chapter(string c) { foreach (var n in Career.NeedsOf(c)) Chapter(n); done.UnionWith(Career.Lessons.Where(x => x.Chapter == c).Select(x => x.Id)); }
    void Lesson(Level x)
    {
        foreach (var n in Career.NeedsOf(x.Chapter)) Chapter(n);
        done.UnionWith(Career.Lessons.Where(y => y.Chapter == x.Chapter).TakeWhile(y => y != x).Select(y => y.Id));
    }
    void Need(Level x)
    {
        if (x.Kind == LevelKind.Lesson) { Lesson(x); return; }
        foreach (var r in x.Requires) { var y = L(r); done.Add(r); Need(y); }
    }
    Need(l);
    return done;
}

// The board solves its level, using only parts the player has at that point.
void Check(string what)
{
    var allowed = Library.Available(level, DoneBefore(level));
    var used = board.Nodes.Where(n => !n.IsIO).Select(n => n.Type).Distinct().Where(t => !allowed.Contains(t)).ToList();
    bool ok = Passes();
    string cost = level.Kind == LevelKind.Contract ? $" [cost {Career.Cost(board)}, budget {level.Budget}]" : "";
    Expect(ok && used.Count == 0, $"{level.Id}: {what}{cost}{(used.Count > 0 ? " (uses parts it doesn't have: " + string.Join(", ", used) + ")" : "")}");
}

// A board holding just one part, wired pin for pin to the level's terminals.
void Single(string id, string type)
{
    New(id);
    Part("x", type);
    var spec = Library.Chips[type];
    for (int k = 0; k < level.Inputs.Length; k++) W("IN:" + level.Inputs[k], "x." + spec.Inputs[k]);
    for (int k = 0; k < level.Outputs.Length; k++) W("x." + spec.Outputs[k], "OUT:" + level.Outputs[k]);
}

// Any truth table from MUXes: split on one source at a time, a HIGH for 1 and an unwired input for 0.
// Returns the wire source for the output, or null for a steady 0.
int muxes = 0;
string Tree(string[] sources, Func<bool[], bool> f)
{
    string Build(int depth, bool[] fixedBits)
    {
        if (depth < 0)
        {
            if (!f(fixedBits)) return null;
            if (!parts.ContainsKey("one")) Part("one", "HIGH");
            return "one.Y";
        }
        var lo = (bool[])fixedBits.Clone(); lo[depth] = false;
        var hi = (bool[])fixedBits.Clone(); hi[depth] = true;
        string a = Build(depth - 1, lo), b = Build(depth - 1, hi);
        if (a == b) return a;
        string m = "mux" + muxes++;
        Part(m, "MUX");
        W(sources[depth].StartsWith("IN:") || sources[depth].Contains('.') ? sources[depth] : "IN:" + sources[depth], m + ".SEL");
        if (a is not null) W(a, m + ".A");
        if (b is not null) W(b, m + ".B");
        return m + ".OUT";
    }
    return Build(sources.Length - 1, new bool[sources.Length]);
}
void TableOutputs()
{
    var ins = level.Inputs.Select(n => "IN:" + n).ToArray();
    for (int k = 0; k < level.Outputs.Length; k++)
    {
        int kk = k;
        var src = Tree(ins, b => level.Spec(b)[kk]);
        if (src is not null) W(src, "OUT:" + level.Outputs[k]);
    }
}

Console.WriteLine("Built-in parts against their lessons");
foreach (var l in Career.Lessons.Where(l => l.Unlocks is not null))
{
    Single(l.Id, l.Unlocks);
    Expect(Passes(), $"{l.Id} with the {l.Unlocks} part");
}
var bp = Blueprints.For(new SaveGame(), "REG");
level = bp.Level; board = bp.Board; Expect(Passes(), "REG as a NAND flip-flop (loops + CLK)");

Console.WriteLine("Memory lessons from gates");
New("m-delay"); Part("r", "REG"); W("IN:IN", "r.D"); W("r.Q", "OUT:OUT"); Check("a REG");
New("m-toggle"); Part("r", "REG"); Part("x", "XOR"); W("IN:T", "x.A"); W("r.Q", "x.B"); W("x.Y", "r.D"); W("r.Q", "OUT:Q"); Check("REG + XOR");
New("m-hold"); Part("r", "REG"); Part("m", "MUX"); W("IN:LOAD", "m.SEL"); W("r.Q", "m.A"); W("IN:D", "m.B"); W("m.OUT", "r.D"); W("r.Q", "OUT:Q"); Check("REG + MUX");
New("m-count"); Part("r0", "REG"); Part("r1", "REG"); Part("h0", "HALF ADD"); Part("h1", "HALF ADD");
W("IN:EN", "h0.A"); W("r0.Q", "h0.B"); W("h0.SUM", "r0.D"); W("h0.CARRY", "h1.A"); W("r1.Q", "h1.B"); W("h1.SUM", "r1.D"); W("r0.Q", "OUT:Q0"); W("r1.Q", "OUT:Q1");
Check("REGs + half adders");

Console.WriteLine("Input");
New("i-edge"); Part("r", "REG"); Part("n", "NOT"); Part("a", "AND");
W("IN:IN", "r.D"); W("r.Q", "n.A"); W("IN:IN", "a.A"); W("n.Y", "a.B"); W("a.Y", "OUT:RISE"); Check("REG, NOT, AND");
New("i-debounce"); Part("last", "REG"); Part("x", "XNOR"); Part("h", "HOLD");
W("IN:IN", "last.D"); W("IN:IN", "x.A"); W("last.Q", "x.B"); W("IN:IN", "h.D"); W("x.Y", "h.LOAD"); W("h.Q", "OUT:OUT"); Check("REG, XNOR, HOLD");
New("i-encode"); Part("o32", "OR"); Part("n2", "NOT"); Part("a", "AND"); Part("o", "OR"); Part("o10", "OR"); Part("any", "OR");
W("IN:K3", "o32.A"); W("IN:K2", "o32.B"); W("o32.Y", "OUT:C1"); W("IN:K2", "n2.A"); W("IN:K1", "a.A"); W("n2.Y", "a.B");
W("IN:K3", "o.A"); W("a.Y", "o.B"); W("o.Y", "OUT:C0"); W("IN:K0", "o10.A"); W("IN:K1", "o10.B"); W("o32.Y", "any.A"); W("o10.Y", "any.B"); W("any.Y", "OUT:ANY");
Check("gates");
New("i-scan"); Part("one", "HIGH"); Part("c", "COUNT2"); Part("n0", "NOT"); Part("n1", "NOT"); Part("hit", "OR");
W("one.Y", "c.EN"); W("c.Q0", "n0.A"); W("c.Q1", "n1.A");
string[][] rows = [["n0.Y", "n1.Y"], ["c.Q0", "n1.Y"], ["n0.Y", "c.Q1"], ["c.Q0", "c.Q1"]];
for (int r = 0; r < 4; r++) { Part("r" + r, "AND"); W(rows[r][0], $"r{r}.A"); W(rows[r][1], $"r{r}.B"); W($"r{r}.Y", "OUT:ROW" + r); }
W("IN:COL0", "hit.A"); W("IN:COL1", "hit.B"); W("hit.Y", "OUT:HIT"); W("IN:COL1", "OUT:K0"); W("c.Q0", "OUT:K1"); W("c.Q1", "OUT:K2");
Check("COUNT2 and a decoder from gates");

Console.WriteLine("Output");
New("o-pwm"); Part("one", "HIGH"); Part("c", "COUNT2"); Part("nc1", "NOT"); Part("nc0", "NOT"); Part("a1", "AND"); Part("e", "XNOR"); Part("a0", "AND"); Part("b", "AND"); Part("o", "OR");
W("one.Y", "c.EN"); W("c.Q1", "nc1.A"); W("c.Q0", "nc0.A"); W("IN:L1", "a1.A"); W("nc1.Y", "a1.B"); W("IN:L1", "e.A"); W("c.Q1", "e.B");
W("IN:L0", "a0.A"); W("nc0.Y", "a0.B"); W("e.Y", "b.A"); W("a0.Y", "b.B"); W("a1.Y", "o.A"); W("b.Y", "o.B"); W("o.Y", "OUT:LED");
Check("COUNT2 and a 2-bit comparison");
// 7-segment from gates, using the untested rows 10 to 15 as don't-cares: 24 parts.
New("o-seg");
{
    void G(string key, string type, string x, string y = null) { Part(key, type); W(x, key + "." + Library.Chips[type].Inputs[0]); if (y is not null) W(y, key + "." + Library.Chips[type].Inputs[1]); }
    G("na", "NOT", "IN:D0"); G("nb", "NOT", "IN:D1"); G("nc", "NOT", "IN:D2");
    G("ca", "XNOR", "IN:D2", "IN:D0"); G("a1", "OR", "IN:D3", "IN:D1"); G("A", "OR", "a1.Y", "ca.Y");               // A = D3 + D1 + (D2 XNOR D0)
    G("ba", "XNOR", "IN:D1", "IN:D0"); G("B", "OR", "nc.Y", "ba.Y");                                                // B = !D2 + (D1 XNOR D0)
    G("c1", "OR", "IN:D2", "nb.Y"); G("C", "OR", "c1.Y", "IN:D0");                                                  // C = D2 + !D1 + D0
    G("cb", "AND", "IN:D2", "IN:D1"); G("n7", "NAND", "cb.Y", "IN:D0"); G("D", "AND", "A.Y", "n7.Y");              // D = A, except 7
    G("e1", "OR", "nc.Y", "IN:D1"); G("E", "AND", "na.Y", "e1.Y");                                                  // E = !D0 (!D2 + D1)
    G("f1", "NOR", "IN:D1", "IN:D0"); G("f2", "NAND", "IN:D1", "IN:D0"); G("f3", "AND", "IN:D2", "f2.Y"); G("f4", "OR", "IN:D3", "f1.Y"); G("F", "OR", "f4.Y", "f3.Y");
    G("g1", "XOR", "IN:D1", "IN:D2"); G("g2", "AND", "IN:D2", "na.Y"); G("g3", "OR", "IN:D3", "g1.Y"); G("Gs", "OR", "g3.Y", "g2.Y");
    foreach (var (k, o) in new[] { ("A", "A"), ("B", "B"), ("C", "C"), ("D", "D"), ("E", "E"), ("F", "F"), ("Gs", "G") }) W(k + ".Y", "OUT:" + o);
}
Check($"gates with don't-cares ({board.PartCount} parts)");
New("o-mux"); Part("one", "HIGH"); Part("t", "TOGGLE"); Part("n", "NOT"); Part("seg", "SEG7");
W("one.Y", "t.T"); W("t.Q", "n.A"); W("n.Y", "OUT:DIG0"); W("t.Q", "OUT:DIG1");
for (int b = 0; b < 4; b++) { Part("m" + b, "MUX"); W("t.Q", $"m{b}.SEL"); W("IN:X" + b, $"m{b}.A"); W("IN:Y" + b, $"m{b}.B"); W($"m{b}.OUT", "seg.D" + b); }
foreach (var s in "ABCDEFG") W("seg." + s, "OUT:" + s);
Check("TOGGLE, MUXes, SEG7");

Console.WriteLine("Serial");
New("s-parity"); Part("x1", "XOR"); Part("x2", "XOR"); Part("x3", "XOR");
W("IN:D0", "x1.A"); W("IN:D1", "x1.B"); W("IN:D2", "x2.A"); W("IN:D3", "x2.B"); W("x1.Y", "x3.A"); W("x2.Y", "x3.B"); W("x3.Y", "OUT:P"); Check("XORs");
New("s-sipo");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); W(b == 0 ? "IN:IN" : $"r{b - 1}.Q", $"r{b}.D"); W($"r{b}.Q", "OUT:Q" + b); }
Check("REGs in a row");
New("s-piso");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); Part("m" + b, "MUX"); }
for (int b = 0; b < 4; b++) { W("IN:LOAD", $"m{b}.SEL"); if (b < 3) W($"r{b + 1}.Q", $"m{b}.A"); W("IN:D" + b, $"m{b}.B"); W($"m{b}.OUT", $"r{b}.D"); }
W("r0.Q", "OUT:OUT"); Check("REGs and MUXes");
New("s-tx"); Part("s", "REG"); Part("p", "PISO4"); Part("o", "REG"); Part("nor", "NOR");
W("IN:SEND", "s.D"); W("IN:SEND", "p.LOAD");
for (int b = 0; b < 4; b++) { Part("n" + b, "NOT"); W("IN:D" + b, $"n{b}.A"); W($"n{b}.Y", "p.D" + b); }
W("p.OUT", "o.D"); W("s.Q", "nor.A"); W("o.Q", "nor.B"); W("nor.Y", "OUT:TX"); Check("inverted data in a PISO4");
New("s-rx"); Part("busy", "REG"); Part("cnt", "COUNT2"); Part("c3", "AND"); Part("done", "AND"); Part("nrx", "NOT"); Part("ndone", "NOT"); Part("m", "MUX");
Part("sh", "SHIFT4"); Part("rdy", "REG");
W("busy.Q", "cnt.EN"); W("cnt.Q0", "c3.A"); W("cnt.Q1", "c3.B"); W("busy.Q", "done.A"); W("c3.Y", "done.B");
W("IN:RX", "nrx.A"); W("done.Y", "ndone.A"); W("busy.Q", "m.SEL"); W("nrx.Y", "m.A"); W("ndone.Y", "m.B"); W("m.OUT", "busy.D");
W("IN:RX", "sh.IN"); W("done.Y", "rdy.D"); W("rdy.Q", "OUT:READY");
string[] rxData = ["sh.Q2", "sh.Q1", "sh.Q0", "IN:RX"];
for (int b = 0; b < 4; b++) { Part("h" + b, "HOLD"); W(rxData[b], $"h{b}.D"); W("done.Y", $"h{b}.LOAD"); W($"h{b}.Q", "OUT:D" + b); }
Check("busy flag, COUNT2, SHIFT4, HOLDs");

Console.WriteLine("Ports and interrupts");
New("p-dec"); Part("n0", "NOT"); Part("n1", "NOT"); W("IN:A0", "n0.A"); W("IN:A1", "n1.A");
string[][] addr = [["n0.Y", "n1.Y"], ["IN:A0", "n1.Y"], ["n0.Y", "IN:A1"], ["IN:A0", "IN:A1"]];
for (int y = 0; y < 4; y++) { Part("a" + y, "AND"); Part("e" + y, "AND"); W(addr[y][0], $"a{y}.A"); W(addr[y][1], $"a{y}.B"); W($"a{y}.Y", $"e{y}.A"); W("IN:EN", $"e{y}.B"); W($"e{y}.Y", "OUT:Y" + y); }
Check("gates");
New("p-port"); Part("d", "DEC2"); W("IN:A0", "d.A0"); W("IN:A1", "d.A1"); W("IN:WR", "d.EN");
for (int b = 0; b < 4; b++) { Part("h" + b, "HOLD"); W("IN:D" + b, $"h{b}.D"); W("d.Y2", $"h{b}.LOAD"); W($"h{b}.Q", "OUT:Q" + b); }
Check("DEC2 + HOLDs");
New("p-irq"); Part("e", "EDGE"); Part("f", "REG"); Part("na", "NOT"); Part("k", "AND"); Part("o", "OR");
W("IN:REQ", "e.IN"); W("IN:ACK", "na.A"); W("f.Q", "k.A"); W("na.Y", "k.B"); W("e.RISE", "o.A"); W("k.Y", "o.B"); W("o.Y", "f.D"); W("f.Q", "OUT:INT");
Check("EDGE + REG");
New("p-pic"); Part("i0", "IRQ"); Part("i1", "IRQ"); Part("a0", "AND"); Part("a1", "AND"); Part("o", "OR"); Part("n", "NOT"); Part("v", "AND"); Part("k0", "AND"); Part("k1", "AND");
W("IN:REQ0", "i0.REQ"); W("IN:REQ1", "i1.REQ"); W("i0.INT", "a0.A"); W("IN:M0", "a0.B"); W("i1.INT", "a1.A"); W("IN:M1", "a1.B");
W("a0.Y", "o.A"); W("a1.Y", "o.B"); W("o.Y", "OUT:INT"); W("a0.Y", "n.A"); W("n.Y", "v.A"); W("a1.Y", "v.B"); W("v.Y", "OUT:VEC");
W("IN:ACK", "k0.A"); W("a0.Y", "k0.B"); W("k0.Y", "i0.ACK"); W("IN:ACK", "k1.A"); W("v.Y", "k1.B"); W("k1.Y", "i1.ACK");
Check("two IRQs and gates");

Console.WriteLine("I/O contracts");
New("barcode"); Part("p", "PAR4"); Part("x", "XNOR");
for (int b = 0; b < 4; b++) W("IN:D" + b, "p.D" + b);
W("p.P", "x.A"); W("IN:P", "x.B"); W("x.Y", "OUT:OK"); Check("PAR4 + XNOR");
New("caps-lock"); Part("e", "EDGE"); Part("t", "TOGGLE"); W("IN:KEY", "e.IN"); W("e.RISE", "t.T"); W("t.Q", "OUT:LED"); Check("EDGE + TOGGLE");
New("knob"); Part("e", "EDGE"); Part("nb", "NOT"); Part("up", "AND"); Part("dn", "AND");
W("IN:A", "e.IN"); W("IN:B", "nb.A"); W("e.RISE", "up.A"); W("nb.Y", "up.B"); W("e.RISE", "dn.A"); W("IN:B", "dn.B"); W("up.Y", "OUT:UP"); W("dn.Y", "OUT:DOWN");
Check("EDGE + gates");
New("scoreboard"); Part("s", "SEG7"); Part("o1", "OR"); Part("o2", "OR"); Part("o", "OR");
for (int b = 0; b < 4; b++) W("IN:D" + b, "s.D" + b);
W("IN:D0", "o1.A"); W("IN:D1", "o1.B"); W("IN:D2", "o2.A"); W("IN:D3", "o2.B"); W("o1.Y", "o.A"); W("o2.Y", "o.B");
foreach (var s in "ABCDEFG") { Part("g" + s, "AND"); W("s." + s, $"g{s}.A"); W("o.Y", $"g{s}.B"); W($"g{s}.Y", "OUT:" + s); }
Check("SEG7 with blanking");
New("baud"); Part("c", "COUNT2"); Part("a", "AND"); Part("t", "AND");
W("IN:EN", "c.EN"); W("c.Q0", "a.A"); W("c.Q1", "a.B"); W("a.Y", "t.A"); W("IN:EN", "t.B"); W("t.Y", "OUT:TICK"); Check("COUNT2 + ANDs");

Console.WriteLine("Kestrel Kiosks");
New("kk-keypad"); Part("e", "ENC4"); Part("nl", "NOT"); Part("key", "AND"); Part("c0", "AND"); Part("c1", "AND"); Part("beep", "AND");
for (int b = 0; b < 4; b++) W("IN:K" + b, "e.K" + b);
W("IN:LOCK", "nl.A"); W("e.ANY", "key.A"); W("nl.Y", "key.B"); W("e.C0", "c0.A"); W("nl.Y", "c0.B"); W("e.C1", "c1.A"); W("nl.Y", "c1.B");
W("e.ANY", "beep.A"); W("IN:LOCK", "beep.B"); W("c0.Y", "OUT:C0"); W("c1.Y", "OUT:C1"); W("key.Y", "OUT:KEY"); W("beep.Y", "OUT:BEEP");
Check("ENC4 + gates");
New("kk-press"); Part("d", "DEBOUNCE"); Part("e", "EDGE"); W("IN:KEY", "d.IN"); W("d.OUT", "e.IN"); W("e.RISE", "OUT:DIGIT"); Check("DEBOUNCE + EDGE");
New("kk-price"); Part("s", "SEG7"); Part("o21", "OR"); Part("big", "AND"); Part("nb", "NOT"); Part("nbl", "NOT"); Part("ok", "AND"); Part("og", "OR"); Part("g", "AND");
for (int b = 0; b < 4; b++) W("IN:D" + b, "s.D" + b);
W("IN:D2", "o21.A"); W("IN:D1", "o21.B"); W("IN:D3", "big.A"); W("o21.Y", "big.B"); W("big.Y", "nb.A"); W("IN:BLANK", "nbl.A"); W("nb.Y", "ok.A"); W("nbl.Y", "ok.B");
foreach (var s in "ABCDEF") { Part("g" + s, "AND"); W("s." + s, $"g{s}.A"); W("ok.Y", $"g{s}.B"); W($"g{s}.Y", "OUT:" + s); }
W("s.G", "og.A"); W("big.Y", "og.B"); W("og.Y", "g.A"); W("nbl.Y", "g.B"); W("g.Y", "OUT:G");
Check("SEG7, a dash and blanking");
New("kk-printer"); Part("t", "TX4"); Part("p", "PAR4"); Part("h", "HOLD"); Part("np", "NOT"); Part("x", "NAND"); Part("a", "AND");
W("IN:SEND", "t.SEND");
for (int b = 0; b < 4; b++) { W("IN:D" + b, "t.D" + b); W("IN:D" + b, "p.D" + b); }
W("p.P", "h.D"); W("IN:SEND", "h.LOAD");
for (int k = 1; k <= 6; k++) { Part("d" + k, "REG"); W(k == 1 ? "IN:SEND" : $"d{k - 1}.Q", $"d{k}.D"); }
W("h.Q", "np.A"); W("d6.Q", "x.A"); W("np.Y", "x.B"); W("t.TX", "a.A"); W("x.Y", "a.B"); W("a.Y", "OUT:TX");
Check("TX4, PAR4 and a 6-tick delay for the parity bit");
New("kk-card"); Part("last", "REG"); Part("ch", "XOR"); Part("f", "REG"); Part("na", "NOT"); Part("k", "AND"); Part("o", "OR");
W("IN:CARD", "last.D"); W("IN:CARD", "ch.A"); W("last.Q", "ch.B"); W("IN:ACK", "na.A"); W("f.Q", "k.A"); W("na.Y", "k.B");
W("ch.Y", "o.A"); W("k.Y", "o.B"); W("o.Y", "f.D"); W("f.Q", "OUT:INT"); W("IN:CARD", "OUT:LED");
Check("change detector and a flag");
New("kk-board"); Part("d", "DEC2"); Part("lamp", "HOLD"); W("IN:A0", "d.A0"); W("IN:A1", "d.A1"); W("IN:WR", "d.EN");
for (int b = 0; b < 4; b++) { Part("h" + b, "HOLD"); W("IN:D" + b, $"h{b}.D"); W("d.Y0", $"h{b}.LOAD"); W($"h{b}.Q", "OUT:Q" + b); }
W("d.Y1", "OUT:PRINT"); W("IN:D0", "lamp.D"); W("d.Y3", "lamp.LOAD"); W("lamp.Q", "OUT:LAMP");
Check("DEC2 + HOLDs");

Console.WriteLine("Shared clocked contracts");
New("press"); Part("r", "REG"); Part("n", "NOT"); Part("a", "AND");
W("IN:PRESS", "r.D"); W("r.Q", "n.A"); W("IN:PRESS", "a.A"); W("n.Y", "a.B"); W("a.Y", "OUT:PULSE"); Check("REG, NOT, AND");
New("debounce"); Part("r", "REG"); Part("a", "AND"); W("IN:IN", "r.D"); W("IN:IN", "a.A"); W("r.Q", "a.B"); W("a.Y", "OUT:OUT"); Check("REG + AND");
New("blinker"); Part("r", "REG"); Part("n", "NOT"); Part("a", "AND");
W("r.Q", "n.A"); W("IN:TURN", "a.A"); W("n.Y", "a.B"); W("a.Y", "r.D"); W("r.Q", "OUT:LAMP"); Check("REG, NOT, AND");
New("turnstile"); Part("r", "REG"); Part("np", "NOT"); Part("k", "AND"); Part("o", "OR");
W("IN:PUSH", "np.A"); W("r.Q", "k.A"); W("np.Y", "k.B"); W("IN:COIN", "o.A"); W("k.Y", "o.B"); W("o.Y", "r.D"); W("r.Q", "OUT:OPEN"); Check("REG + gates");
New("traffic"); Part("c", "COUNT2"); Part("g", "NOR");
W("IN:RUN", "c.EN"); W("c.Q0", "g.A"); W("c.Q1", "g.B"); W("g.Y", "OUT:GREEN"); W("c.Q0", "OUT:AMBER"); W("c.Q1", "OUT:RED"); Check("COUNT2 + NOR");
New("credit"); Part("q0", "REG"); Part("q1", "REG"); Part("z", "NOR"); Part("nq1", "NOT"); Part("one", "AND"); Part("m0", "MUX"); Part("m1", "MUX"); Part("v", "AND");
W("q0.Q", "z.A"); W("q1.Q", "z.B"); W("q1.Q", "nq1.A"); W("q0.Q", "one.A"); W("nq1.Y", "one.B");
W("IN:COIN", "m0.SEL"); W("q0.Q", "m0.A"); W("z.Y", "m0.B"); W("m0.OUT", "q0.D");
W("IN:COIN", "m1.SEL"); W("q1.Q", "m1.A"); W("one.Y", "m1.B"); W("m1.OUT", "q1.D");
W("IN:COIN", "v.A"); W("q1.Q", "v.B"); W("v.Y", "OUT:VEND"); Check("a counter to 3 from REGs");
New("bitsy-warn"); Part("r", "REG"); Part("o", "OR"); Part("nr", "NOT"); Part("a", "AND");
W("IN:HIT", "o.A"); W("r.Q", "o.B"); W("IN:RESET", "nr.A"); W("o.Y", "a.A"); W("nr.Y", "a.B"); W("a.Y", "r.D"); W("r.Q", "OUT:WARN"); Check("REG + gates");
New("bitsy-parcels"); Part("q0", "REG"); Part("q1", "REG");
{
    string[] src = ["q0.Q", "q1.Q", "IN:LOAD", "IN:DROP"];
    int Next(bool[] b) { int s = (b[0] ? 1 : 0) | (b[1] ? 2 : 0); return b[2] && !b[3] ? Math.Min(s + 1, 3) : b[3] && !b[2] ? Math.Max(s - 1, 0) : s; }
    W(Tree(src, b => (Next(b) & 1) != 0), "q0.D"); W(Tree(src, b => (Next(b) & 2) != 0), "q1.D");
    W(Tree(src[..2], b => b[0] && b[1]), "OUT:FULL"); W(Tree(src[..2], b => !b[0] && !b[1]), "OUT:EMPTY");
}
Check("REGs + MUX trees");

Console.WriteLine("Combinational contracts (MUX trees from the spec)");
foreach (var c in Career.Contracts.Where(c => c.Spec is not null && c.Sequence is null && !c.Id.StartsWith("kk-") && c.Id is not ("barcode" or "scoreboard")))
{
    Use(c); TableOutputs();
    var allowed = Library.Available(level, DoneBefore(level));
    bool fair = board.Nodes.Where(n => !n.IsIO).All(n => allowed.Contains(n.Type));
    Expect(Passes() && fair, $"{c.Id}");
}

Console.WriteLine("Structure");
var checkedIds = new HashSet<string>();
// Every clocked contract above was wired by hand: make sure none was forgotten.
var handWired = new[] { "press", "debounce", "blinker", "turnstile", "traffic", "credit", "bitsy-warn", "bitsy-parcels", "caps-lock", "knob", "baud", "kk-press", "kk-printer", "kk-card", "kk-board" };
var missingSeq = Career.Contracts.Where(c => c.Sequence is not null && !handWired.Contains(c.Id)).Select(c => c.Id).ToList();
Expect(missingSeq.Count == 0, $"every clocked contract has a reference board{(missingSeq.Count > 0 ? " (missing " + string.Join(", ", missingSeq) + ")" : "")}");
foreach (var c in Career.Contracts)
    foreach (var r in c.Requires)
        if (Library.Levels.All(l => l.Id != r)) { Console.WriteLine($"  {c.Id} requires missing level {r}: FAIL"); fails++; }
Expect(Career.Story.Count(l => l.Finale) == 1, "exactly one finale");
var noGuide = Career.Lessons.Where(l => LessonGuides.For(l.Id) is null).Select(l => l.Id).ToList();
Expect(noGuide.Count == 0, $"every lesson has a guide{(noGuide.Count > 0 ? " (missing " + string.Join(", ", noGuide) + ")" : "")}");
var chapters = Career.Lessons.Select(l => l.Chapter).Distinct().ToList();
Expect(chapters.SequenceEqual(["Basics", "Memory", "Input", "Output", "Serial", "Ports and interrupts"]), "chapters: " + string.Join(", ", chapters));
// Chapters open in the right order.
{
    var save = new SaveGame { Completed = new HashSet<string>(Career.Lessons.Where(l => l.Chapter == "Basics").Select(l => l.Id)) };
    bool First(string ch) => Career.IsUnlocked(Career.Lessons.First(l => l.Chapter == ch), save);
    bool afterBasics = First("Memory") && !First("Input") && !First("Serial");
    save.Completed.UnionWith(Career.Lessons.Where(l => l.Chapter == "Memory").Select(l => l.Id));
    bool afterMemory = First("Input") && First("Output") && First("Serial") && !First("Ports and interrupts");
    save.Completed.UnionWith(Career.Lessons.Where(l => l.Chapter is "Input" or "Serial").Select(l => l.Id));
    Expect(afterBasics && afterMemory && First("Ports and interrupts"), "chapters open after the ones they build on");
}
// Workshop: a chip around a built-in I/O part with memory compiles and behaves.
{
    var gs = new SaveGame();
    var ws = Workshop.LevelFor("PRESS1", ["IN"], ["P"]);
    Use(ws); Part("e", "EDGE"); W("IN:IN", "e.IN"); W("e.RISE", "OUT:P");
    Expect(Workshop.Save(gs, ws, board) is null && gs.CustomChips[0].StateBits == 1, "a workshop chip holding an EDGE saves");
    New("i-edge"); Part("x", "PRESS1"); W("IN:IN", "x.IN"); W("x.P", "OUT:RISE");
    Expect(Passes(), "and passes the edge detector lesson");
}

Console.WriteLine("German");
{
    Loc.Language = "de";
    var missing = new List<string>();
    // Words that read the same in German, so their entry maps to itself.
    string[] same = ["Sandbox", "Bit 1", "Bit 2", "Polling", "Interrupts"];
    void Need(string text) { if (!string.IsNullOrEmpty(text) && text.Any(char.IsLower) && !same.Contains(text) && Loc.T(text) == text) missing.Add(text); }
    foreach (var l in Library.Levels)
    {
        if (l.Title != l.Unlocks && l.Title.Any(char.IsLower)) Need(l.Title);
        Need(l.Description);
        if (l.Contact is { } contact) Need(contact);
    }
    foreach (var c in chapters) Need(c);
    foreach (var c in Library.Chips.Values) Need(c.Summary);
    foreach (var a in Achievements.All) { Need(a.Title); Need(a.Description); }
    foreach (var l in Career.Lessons)
        if (LessonGuides.For(l.Id) is { } g)
        {
            Need(g.Heading);
            foreach (var t in g.Explain.Concat(g.Tips)) Need(t);
            foreach (var q in g.Quiz) { Need(q.Question); Need(q.Why); foreach (var a in q.Answers) Need(a); }
        }
    foreach (var m in missing.Distinct()) Console.WriteLine("    no German: " + (m.Length > 90 && Environment.GetEnvironmentVariable("FULL") is null ? m[..90] + "…" : m).Replace("\n", "\\n"));
    Loc.Language = "en";
    Expect(missing.Count == 0, "every lesson, job, chip, achievement and guide has German text");
}

Console.WriteLine(fails == 0 ? "ALL OK" : $"{fails} FAILED");
return fails == 0 ? 0 : 1;
