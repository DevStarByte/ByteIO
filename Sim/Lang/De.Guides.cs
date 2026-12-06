namespace ByteIO.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Guides = new()
    {
        // ---- Lesson guides: not ----
        ["One gate to start from"] = "Ein Gatter als Anfang",
        ["Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on)."] =
            "Alles in einem Computer besteht aus winzigen Schaltern, den Gattern. Jede Leitung trägt ein Bit: 0 (aus) oder 1 (an).",
        ["You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1."] =
            "Du beginnst mit einem einzigen Gatter, NAND. Sein Ausgang ist nur dann 0, wenn beide Eingänge 1 sind. In allen anderen Fällen gibt es 1 aus.",
        ["A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them."] =
            "Ein NOT-Gatter (ein Inverter) dreht ein Bit um: Aus 0 wird 1 und aus 1 wird 0. Schau dir die NAND-Tabelle an: Wenn beide Eingänge gleich sind, ist der Ausgang das Gegenteil davon.",
        ["Drag from one pin to another to draw a wire. One output can feed as many inputs as you like."] =
            "Zieh von einem Pin zu einem anderen, um eine Leitung zu legen. Ein Ausgang kann beliebig viele Eingänge versorgen.",
        ["Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up."] =
            "Klick links auf einen Eingangsanschluss, um ihn zwischen 0 und 1 umzuschalten, und sieh zu, wie die Signale aufleuchten.",
        ["Feed the same signal into both of the NAND's inputs."] =
            "Führ dasselbe Signal in beide Eingänge des NAND.",
        ["A NAND gets A = 1 and B = 1. What does it output?"] = "Ein NAND bekommt A = 1 und B = 1. Was gibt es aus?",
        ["NAND outputs 0 only when both inputs are 1, and that's this case."] =
            "NAND gibt nur dann 0 aus, wenn beide Eingänge 1 sind – und genau das ist hier der Fall.",
        ["You wire A into both inputs of a NAND. What comes out when A is 0?"] =
            "Du verbindest A mit beiden Eingängen eines NAND. Was kommt heraus, wenn A 0 ist?",
        ["NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."] =
            "NAND(0, 0) = 1. Aus 0 wird also 1 und aus 1 wird 0: Das ist ein NOT.",

        // ---- and ----
        ["Undoing the NOT in NAND"] = "Das NOT in NAND rückgängig machen",
        ["AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\"."] =
            "AND gibt nur dann 1 aus, wenn A und B beide 1 sind. So sagt eine Schaltung „dies UND das muss wahr sein“.",
        ["NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND."] =
            "NAND heißt wörtlich NOT-AND: ein AND mit umgedrehter Antwort. Dreh die Antwort zurück, und du hast AND.",
        ["NOT is in your parts bar now: it's the circuit you just built, packed into one part."] =
            "NOT ist jetzt in deiner Bauteilleiste: Es ist die Schaltung, die du gerade gebaut hast, verpackt in ein Bauteil.",
        ["Two parts are enough."] = "Zwei Bauteile reichen.",
        ["Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement."] =
            "Lust auf eine Herausforderung? Nutze in jeder Lektion nur NAND-Gatter, um den Erfolg „Wahnsinn“ zu bekommen.",
        ["A NAND outputs 0. What are its inputs?"] = "Ein NAND gibt 0 aus. Wie sind seine Eingänge?",
        ["Both 0"] = "Beide 0",
        ["Exactly one of them is 1"] = "Genau einer ist 1",
        ["Both 1"] = "Beide 1",
        ["NAND only outputs 0 when both inputs are 1."] = "NAND gibt nur 0 aus, wenn beide Eingänge 1 sind.",
        ["What do you get when you put a NOT after a NAND?"] = "Was erhältst du, wenn du ein NOT hinter ein NAND setzt?",
        ["NAND again"] = "Wieder NAND",
        ["NAND is AND flipped. Flipping it again gives AND back."] =
            "NAND ist ein umgedrehtes AND. Dreht man es noch einmal um, erhält man wieder AND.",

        // ---- or ----
        ["At least one"] = "Mindestens einer",
        ["OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0."] =
            "OR gibt 1 aus, wenn A 1 ist, wenn B 1 ist oder wenn beide 1 sind. Es ist nur 0, wenn beide Eingänge 0 sind.",
        ["A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0."] =
            "Ein praktischer Trick, das De-Morgan-Gesetz: „A oder B“ ist dasselbe wie „nicht (nicht A und nicht B)“. In Worten: Der Ausgang ist nur 0, wenn A 0 und B 0 ist.",
        ["A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND."] =
            "Ein NAND liefert dir schon „nicht (… und …)“. Du musst also nur die Eingänge umdrehen, bevor sie in ein NAND gehen.",
        ["Put a NOT on each input, then feed both into one NAND."] =
            "Setz ein NOT an jeden Eingang und führ dann beide in ein NAND.",
        ["Check all four input combinations with the switches before you run the tests."] =
            "Prüf alle vier Eingangskombinationen mit den Schaltern, bevor du die Tests startest.",
        ["A = 0 and B = 1. What does OR output?"] = "A = 0 und B = 1. Was gibt OR aus?",
        ["OR needs only one of its inputs to be 1."] = "Bei OR muss nur einer der Eingänge 1 sein.",
        ["Which of these is the same as A OR B?"] = "Welcher dieser Ausdrücke ist dasselbe wie A OR B?",
        ["The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."] =
            "Das NAND der umgedrehten Eingänge ist nur 0, wenn beide umgedrehten Eingänge 1 sind – also wenn A und B beide 0 waren. Das ist genau OR.",

        // ---- nor ----
        ["Not OR"] = "Nicht OR",
        ["NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0."] =
            "NOR ist OR mit umgedrehter Antwort: Es gibt nur 1 aus, wenn beide Eingänge 0 sind.",
        ["Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates."] =
            "Wie NAND ist NOR ein universelles Gatter: Du könntest einen ganzen Computer nur aus NORs bauen. Der Computer, der die Apollo-Missionen zum Mond steuerte, bestand fast nur aus NOR-Gattern.",
        ["You have OR and NOT now. What's the quickest way to flip OR's answer?"] =
            "Du hast jetzt OR und NOT. Wie drehst du die Antwort von OR am schnellsten um?",
        ["From NANDs only it takes four gates: three for the OR and one more to flip it."] =
            "Nur aus NANDs braucht es vier Gatter: drei für das OR und eins, um es umzudrehen.",
        ["A = 1 and B = 0. What does NOR output?"] = "A = 1 und B = 0. Was gibt NOR aus?",
        ["Any 1 on the inputs makes OR give 1, so NOR gives 0."] =
            "Jede 1 an den Eingängen lässt OR 1 ausgeben, also gibt NOR 0 aus.",
        ["For how many of the four input combinations does NOR output 1?"] =
            "Bei wie vielen der vier Eingangskombinationen gibt NOR 1 aus?",
        ["One"] = "Eine",
        ["Two"] = "Zwei",
        ["Three"] = "Drei",
        ["Only for A = 0, B = 0."] = "Nur bei A = 0, B = 0.",

        // ---- xor ----
        ["Different or the same?"] = "Verschieden oder gleich?",
        ["XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same."] =
            "XOR (exklusives OR) gibt 1 aus, wenn A und B verschieden sind, und 0, wenn sie gleich sind.",
        ["It's OR without the \"both\" case: (A OR B) AND NOT (A AND B)."] =
            "Es ist OR ohne den Fall „beide“: (A OR B) AND NOT (A AND B).",
        ["XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR."] =
            "XOR ist das Herzstück beim Addieren. Binär ist 1 + 1 = 10, also ist das niedrige Bit einer Summe 0, wenn beide Bits 1 sind: genau XOR.",
        ["One way: feed A and B into an OR and into a NAND, then AND the two results together."] =
            "Ein Weg: Führ A und B in ein OR und in ein NAND und verknüpf dann beide Ergebnisse mit AND.",
        ["From NANDs only it takes just four gates: share the first NAND's output with two of the others."] =
            "Nur aus NANDs braucht es bloß vier Gatter: Teil den Ausgang des ersten NAND mit zwei der anderen.",
        ["A = 1 and B = 1. What does XOR output?"] = "A = 1 und B = 1. Was gibt XOR aus?",
        ["The inputs are the same, so XOR gives 0."] = "Die Eingänge sind gleich, also gibt XOR 0 aus.",
        ["Which of these is A XOR B?"] = "Welcher dieser Ausdrücke ist A XOR B?",
        ["OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."] =
            "OR sagt: Mindestens einer ist 1. NAND sagt: Nicht beide sind 1. Zusammen: Genau einer ist 1.",

        // ---- xnor ----
        ["An equality check"] = "Eine Gleichheitsprüfung",
        ["XNOR is XOR flipped: it outputs 1 when A and B are the same."] =
            "XNOR ist ein umgedrehtes XOR: Es gibt 1 aus, wenn A und B gleich sind.",
        ["That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon."] =
            "Damit ist es ein Vergleicher für einzelne Bits: XNOR beantwortet „Sind diese beiden Bits gleich?“. Das brauchst du bald für EQ3.",
        ["You have XOR and NOT."] = "Du hast XOR und NOT.",
        ["From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT."] =
            "Nur aus NANDs: das XOR aus vier NANDs plus ein weiteres NAND als NOT.",
        ["A = 0 and B = 0. What does XNOR output?"] = "A = 0 und B = 0. Was gibt XNOR aus?",
        ["Both are 0, so they're equal and XNOR gives 1."] = "Beide sind 0, also gleich, und XNOR gibt 1 aus.",
        ["XNOR(A, B) is 1. What do you know?"] = "XNOR(A, B) ist 1. Was weißt du?",
        ["A and B are both 1"] = "A und B sind beide 1",
        ["A and B are equal"] = "A und B sind gleich",
        ["A and B are different"] = "A und B sind verschieden",
        ["XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."] =
            "XNOR ist 1 bei 0, 0 und bei 1, 1: immer dann, wenn die Bits übereinstimmen.",

        // ---- half ----
        ["Adding two bits"] = "Zwei Bits addieren",
        ["Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary)."] =
            "Binär gibt es nur zwei Ziffern, 0 und 1, aber Addieren funktioniert genau wie auf Papier: 0 + 0 = 0, 0 + 1 = 1 und 1 + 1 = 10 (das ist 2 in binär).",
        ["So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column."] =
            "Zwei Bits zu addieren ergibt also eine zweistellige Antwort. Das niedrige Bit ist SUM. Das hohe Bit ist CARRY: der Übertrag, die 1, die du in die nächste Spalte mitnimmst.",
        ["Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are."] =
            "Schau dir die Tabelle an: SUM ist 1, wenn genau ein Eingang 1 ist. CARRY ist nur 1, wenn beide es sind.",
        ["This chip has two outputs, and each one gets its own gate."] =
            "Dieser Chip hat zwei Ausgänge, und jeder bekommt sein eigenes Gatter.",
        ["SUM behaves like a gate you already know. So does CARRY."] =
            "SUM verhält sich wie ein Gatter, das du schon kennst. CARRY ebenfalls.",
        ["What is 1 + 1 in binary?"] = "Was ist 1 + 1 in binär?",
        ["Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."] =
            "Binär 10 bedeutet eine 2 und keine 1. Also ist SUM 0 und CARRY 1.",
        ["Which gate gives a half adder's CARRY?"] = "Welches Gatter liefert das CARRY eines Halbaddierers?",
        ["CARRY is 1 only when both bits are 1: that's AND."] = "CARRY ist nur 1, wenn beide Bits 1 sind: Das ist AND.",

        // ---- full ----
        ["Carrying the one"] = "Die Eins im Übertrag",
        ["When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN)."] =
            "Wenn du Zahlen mit mehr als einem Bit addierst, muss jede Spalte drei Bits addieren: A, B und den Übertrag aus der Spalte rechts daneben (CIN).",
        ["The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column."] =
            "Das Ergebnis ist höchstens 3, also reichen zwei Ausgangsbits: SUM, das niedrige Bit, und COUT, der Übertrag in die nächste Spalte.",
        ["Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder."] =
            "Häng Volladdierer hintereinander, jedes COUT in das CIN des nächsten, und du kannst Zahlen beliebiger Breite addieren. Das nennt man Ripple-Carry-Addierer.",
        ["First add A and B with one half adder. Then add CIN to that sum with a second half adder."] =
            "Addier zuerst A und B mit einem Halbaddierer. Dann addier CIN mit einem zweiten Halbaddierer zu dieser Summe.",
        ["There's a carry out if either half adder carried. They can never both carry, so one OR joins them."] =
            "Es gibt einen Übertrag, wenn einer der Halbaddierer einen hatte. Beide können nie gleichzeitig einen haben, also verbindet ein OR sie.",
        ["A = 1, B = 1 and CIN = 1. What are SUM and COUT?"] = "A = 1, B = 1 und CIN = 1. Was sind SUM und COUT?",
        ["SUM 1, COUT 1"] = "SUM 1, COUT 1",
        ["SUM 0, COUT 1"] = "SUM 0, COUT 1",
        ["SUM 1, COUT 0"] = "SUM 1, COUT 0",
        ["1 + 1 + 1 = 3, which is 11 in binary."] = "1 + 1 + 1 = 3, und das ist 11 in binär.",
        ["In a chain of full adders, where does COUT go?"] = "Wohin geht COUT in einer Kette von Volladdierern?",
        ["Into the next column's CIN"] = "In das CIN der nächsten Spalte",
        ["Back into its own A"] = "Zurück in sein eigenes A",
        ["Into its own SUM"] = "In sein eigenes SUM",
        ["The carry moves one column to the left, just like on paper."] =
            "Der Übertrag wandert eine Spalte nach links, genau wie auf Papier.",

        // ---- mux ----
        ["A switch for signals"] = "Eine Weiche für Signale",
        ["A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through."] =
            "Ein Multiplexer (MUX) wählt einen von zwei Eingängen und lässt ihn durch. SEL ist der Wähler: SEL = 0 lässt A durch, SEL = 1 lässt B durch.",
        ["Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets."] =
            "Prozessoren sind voll davon: Ein MUX entscheidet, welcher Wert in ein Register kommt, welches Ergebnis ein Befehl liefert, welche Farbe ein Pixel bekommt.",
        ["Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out."] =
            "Stell es dir als zwei Gatter vor, die ihren Eingang nur durchlassen, wenn er gewählt ist, und ein OR, das zusammenführt, was herauskommt.",
        ["A AND (NOT SEL) is A when SEL is 0, and 0 otherwise."] = "A AND (NOT SEL) ist A, wenn SEL 0 ist, und sonst 0.",
        ["B AND SEL is B when SEL is 1, and 0 otherwise."] = "B AND SEL ist B, wenn SEL 1 ist, und sonst 0.",
        ["OR the two together."] = "Verknüpf die beiden mit OR.",
        ["SEL = 1, A = 0 and B = 1. What does OUT show?"] = "SEL = 1, A = 0 und B = 1. Was zeigt OUT?",
        ["SEL = 1 picks B, and B is 1."] = "SEL = 1 wählt B, und B ist 1.",
        ["What does A AND (NOT SEL) give when SEL is 1?"] = "Was ergibt A AND (NOT SEL), wenn SEL 1 ist?",
        ["Always 0"] = "Immer 0",
        ["NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."] =
            "NOT SEL ist 0, und alles AND 0 ist 0. Das sperrt A, sobald B gewählt ist.",

        // ---- add2 ----
        ["Adding real numbers"] = "Echte Zahlen addieren",
        ["Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2)."] =
            "Zwei Bits fassen eine Zahl von 0 bis 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 und B0 sind die niedrigen Bits (Wert 1), A1 und B1 die hohen Bits (Wert 2).",
        ["Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2."] =
            "Addier Spalte für Spalte, genau wie auf Papier: zuerst die niedrige Spalte, dann die hohe Spalte plus einen etwaigen Übertrag. Der letzte Übertrag wird zu S2.",
        ["The biggest possible sum is 3 + 3 = 6, which is 110 in binary."] =
            "Die größtmögliche Summe ist 3 + 3 = 6, und das ist 110 in binär.",
        ["Nothing carries into the low column, so a half adder is enough there."] =
            "In die niedrige Spalte kommt kein Übertrag, dort reicht also ein Halbaddierer.",
        ["The high column adds A1, B1 and the low column's carry: a job for a full adder."] =
            "Die hohe Spalte addiert A1, B1 und den Übertrag der niedrigen Spalte: ein Job für einen Volladdierer.",
        ["The high column's COUT is S2."] = "Das COUT der hohen Spalte ist S2.",
        ["What is 2 + 3 as a three-bit binary number?"] = "Was ist 2 + 3 als dreistellige Binärzahl?",
        ["2 + 3 = 5 = 4 + 1, which is 101."] = "2 + 3 = 5 = 4 + 1, also 101.",
        ["The low column carries a 1. Where does it go?"] = "Die niedrige Spalte hat einen Übertrag von 1. Wohin geht er?",
        ["Into the high column's CIN"] = "In das CIN der hohen Spalte",
        ["Straight to S2"] = "Direkt zu S2",
        ["Nowhere, it's dropped"] = "Nirgendwohin, er verfällt",
        ["It's added into the next column, just like carrying on paper."] =
            "Er wird in die nächste Spalte addiert, genau wie der Übertrag auf Papier.",

        // ---- eq3 ----
        ["Comparing numbers"] = "Zahlen vergleichen",
        ["Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2."] =
            "Zwei Zahlen sind gleich, wenn jedes ihrer Bits übereinstimmt: A0 mit B0, A1 mit B1 und A2 mit B2.",
        ["You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes."] =
            "Du hast schon eine Gleichheitsprüfung für ein Bit: XNOR. Prüf jedes Bitpaar und sorg dann dafür, dass alle drei Prüfungen Ja sagen.",
        ["Three XNORs, one per pair of bits."] = "Drei XNORs, eins pro Bitpaar.",
        ["Two ANDs combine three results: (x AND y) AND z."] = "Zwei ANDs verknüpfen drei Ergebnisse: (x AND y) AND z.",
        ["Watch the wiring: A0 pairs with B0, not with A1."] = "Achte auf die Verdrahtung: A0 gehört zu B0, nicht zu A1.",
        ["A = 101 and B = 100. Which bit is different?"] = "A = 101 und B = 100. Welches Bit ist verschieden?",
        ["Bit 0 (the lowest)"] = "Bit 0 (das niedrigste)",
        ["Bit 1"] = "Bit 1",
        ["Bit 2"] = "Bit 2",
        ["The rightmost bits are 1 and 0. The other two pairs match."] =
            "Die Bits ganz rechts sind 1 und 0. Die anderen beiden Paare stimmen überein.",
        ["Which gate tells you whether two bits are equal?"] = "Welches Gatter sagt dir, ob zwei Bits gleich sind?",
        ["XNOR is 1 when the bits match."] = "XNOR ist 1, wenn die Bits übereinstimmen.",

        // ---- m-delay ----
        ["Circuits that remember"] = "Schaltungen, die sich erinnern",
        ["So far every output followed the inputs instantly. To count, store or animate anything, a circuit needs memory."] =
            "Bisher folgte jeder Ausgang sofort den Eingängen. Um zu zählen, etwas zu speichern oder zu animieren, braucht eine Schaltung Speicher.",
        ["Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then every memory part stores what's on its input."] =
            "Getaktete Platinen laufen in Takten. In jedem Takt stabilisiert sich die Logik, die Ausgänge werden gelesen, und dann speichert jedes Speicherbauteil, was an seinem Eingang anliegt.",
        ["A REG (register) holds one bit. Its Q output shows what its D input was on the previous tick. Use Step on the board to move the clock one tick at a time, and the timing diagram to see every tick of the test."] =
            "Ein REG (Register) hält ein Bit. Sein Ausgang Q zeigt, was im vorigen Takt an seinem Eingang D lag. Mit „Schritt“ auf der Platine rückst du den Takt einzeln vor, und im Zeitdiagramm siehst du jeden Takt des Tests.",
        ["One REG does the whole job: IN into D, Q out to OUT."] = "Ein REG erledigt alles: IN in D, Q hinaus zu OUT.",
        ["Memory starts at 0, so OUT is 0 on the very first tick."] = "Speicher startet bei 0, also ist OUT im allerersten Takt 0.",
        ["Feeling brave? Use CLK and NAND gates wired in loops instead of the REG. Double-click a REG to see how it's done."] =
            "Mutig? Nimm statt des REG den CLK und NAND-Gatter, die in Schleifen verdrahtet sind. Doppelklick auf ein REG zeigt dir, wie es geht.",
        ["IN was 1 on the last tick and is 0 now. What does a REG wired to IN show on Q right now?"] =
            "IN war im letzten Takt 1 und ist jetzt 0. Was zeigt ein mit IN verbundenes REG gerade an Q?",
        ["Q shows what D was one tick ago."] = "Q zeigt, was D vor einem Takt war.",
        ["When does a REG store a new value?"] = "Wann speichert ein REG einen neuen Wert?",
        ["Whenever its input changes"] = "Immer wenn sich sein Eingang ändert",
        ["On every clock tick"] = "Bei jedem Takt",
        ["Only when the tests start"] = "Nur wenn die Tests starten",
        ["Memory parts only store on a tick, so the logic has time to settle first."] =
            "Speicherbauteile speichern nur im Takt, damit sich die Logik vorher stabilisieren kann.",

        // ---- m-toggle ----
        ["Feedback"] = "Rückkopplung",
        ["A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one."] =
            "Eine Leitung darf vom Ausgang eines REG zurück in die Logik führen, die seinen eigenen Eingang speist. Das ist Rückkopplung: Der nächste Wert kann vom aktuellen abhängen.",
        ["TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0."] =
            "TOGGLE dreht sein gespeichertes Bit in jedem Takt um, in dem T 1 ist, und behält es, wenn T 0 ist.",
        ["Ask yourself: given the current value Q and the input T, what should the next value be?"] =
            "Frag dich: Was soll bei aktuellem Wert Q und Eingang T der nächste Wert sein?",
        ["The next Q is Q when T is 0, and NOT Q when T is 1."] = "Das nächste Q ist Q, wenn T 0 ist, und NOT Q, wenn T 1 ist.",
        ["That's a gate you know: Q XOR T."] = "Das ist ein Gatter, das du kennst: Q XOR T.",
        ["Wire the REG's own q output back into that gate."] = "Führ den eigenen q-Ausgang des REG zurück in dieses Gatter.",
        ["Q is 1 and T is 1. What is Q after the tick?"] = "Q ist 1 und T ist 1. Was ist Q nach dem Takt?",
        ["T = 1 flips it."] = "T = 1 dreht es um.",
        ["Which gate flips a bit only when its other input is 1?"] = "Welches Gatter dreht ein Bit nur um, wenn sein anderer Eingang 1 ist?",
        ["X XOR 0 = X, and X XOR 1 = NOT X."] = "X XOR 0 = X und X XOR 1 = NOT X.",

        // ---- m-hold ----
        ["Load or keep"] = "Laden oder behalten",
        ["Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new."] =
            "Echte Register übernehmen nicht in jedem Takt einen neuen Wert. Sie haben ein LOAD-Signal (oder Enable): Nur wenn es 1 ist, speichern sie etwas Neues.",
        ["When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself."] =
            "Wenn LOAD 0 ist, muss das Register seinen Wert behalten – also seinen eigenen Ausgang in sich zurückführen.",
        ["So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built."] =
            "In jedem Takt gibt es also eine Wahl zwischen zwei Werten: dem neuen D oder dem alten Q. Etwas, das zwischen zwei Werten wählt, hast du schon gebaut.",
        ["A MUX with LOAD on its SEL input."] = "Ein MUX mit LOAD an seinem SEL-Eingang.",
        ["When LOAD is 0, pass the REG's own Q. When it's 1, pass D."] =
            "Wenn LOAD 0 ist, lass das eigene Q des REG durch. Wenn es 1 ist, lass D durch.",
        ["Mind the MUX's pin order: A is picked when SEL is 0."] = "Achte auf die Pin-Reihenfolge des MUX: A wird gewählt, wenn SEL 0 ist.",
        ["LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?"] =
            "LOAD = 0, D = 1, und der gespeicherte Wert ist 0. Was ist nach dem Takt gespeichert?",
        ["LOAD is 0, so it keeps the 0."] = "LOAD ist 0, also behält es die 0.",
        ["What goes into the MUX's A input (picked when SEL is 0)?"] = "Was kommt in den Eingang A des MUX (gewählt, wenn SEL 0 ist)?",
        ["The REG's own Q"] = "Das eigene Q des REG",
        ["When LOAD is 0 the register keeps its value, so its own output is fed back in."] =
            "Wenn LOAD 0 ist, behält das Register seinen Wert, also wird sein eigener Ausgang zurückgeführt.",

        // ---- m-count ----
        ["Counting ticks"] = "Takte zählen",
        ["A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0."] =
            "Ein Zähler ist ein Register, das 1 zu sich selbst addiert. Mit zwei Bits zählt er 0, 1, 2, 3 und springt dann zurück auf 0.",
        ["On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does."] =
            "In jedem Takt ist der nächste Wert der aktuelle Wert plus EN: 1 beim Zählen, 0 in der Pause. Ein Bit zu einer Zahl addieren – genau das macht ein Halbaddierer.",
        ["Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0."] =
            "Q0 wechselt bei jedem gezählten Takt. Q1 wechselt nur, wenn Q0 von 1 zurück auf 0 springt.",
        ["Two REGs: one for Q0 and one for Q1."] = "Zwei REGs: eins für Q0 und eins für Q1.",
        ["One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1."] =
            "Ein Halbaddierer für Bit 0: Q0 + EN. Sein SUM ist das nächste Q0, und sein CARRY geht weiter an Bit 1.",
        ["A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around."] =
            "Ein zweiter Halbaddierer für Bit 1: Q1 + dieser Übertrag. Sein eigener Übertrag verfällt – das ist der Überlauf zurück auf 0.",
        ["The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?"] =
            "Der Zählerstand ist 3 (Q1 = 1, Q0 = 1) und EN = 1. Was ist er nach dem Takt?",
        ["Two bits can't hold 4, so the count wraps around to 0."] = "Zwei Bits können keine 4 fassen, also springt der Zähler auf 0 zurück.",
        ["When does Q1 change?"] = "Wann ändert sich Q1?",
        ["On every tick"] = "In jedem Takt",
        ["When Q0 and EN are both 1"] = "Wenn Q0 und EN beide 1 sind",
        ["When EN is 0"] = "Wenn EN 0 ist",
        ["That's exactly when bit 0 carries."] = "Genau dann hat Bit 0 einen Übertrag.",

        // ---- Career ----
        ["Apprentice"] = "Lehrling",
        ["Technician"] = "Techniker",
        ["Engineer"] = "Ingenieur",
        ["Senior engineer"] = "Senior-Ingenieur",
        ["Chip architect"] = "Chiparchitekt",
        ["Finish the previous lesson first."] = "Schließ zuerst die vorige Lektion ab.",
        ["Finish the tutorial to open the contract board."] = "Schließ das Tutorial ab, um die Auftragstafel zu öffnen.",
        ["Requires the rank {0}."] = "Erfordert den Rang {0}.",
        ["Finish first: {0}."] = "Erst abschließen: {0}.",
        ["Not on offer right now."] = "Derzeit nicht im Angebot.",

        // ---- Blueprints ----
        ["Your own chip, as you built it in the workshop."] = "Dein eigener Chip, so wie du ihn in der Werkstatt gebaut hast.",
        ["NAND is where everything starts. Every other part is built from NAND gates, so there's nothing smaller inside."] =
            "Mit NAND fängt alles an. Jedes andere Bauteil besteht aus NAND-Gattern, also steckt nichts Kleineres darin.",
        ["CLK is the clock itself: it reads 0 while the logic settles, then pulses to 1 on every tick."] =
            "CLK ist der Takt selbst: Er steht auf 0, während sich die Logik stabilisiert, und springt dann in jedem Takt kurz auf 1.",
        ["You build {0} yourself in the {1} lesson. Finish it and you can look inside here."] =
            "Du baust {0} selbst in der Lektion „{1}“. Schließ sie ab, dann kannst du hier hineinschauen.",
        ["You build {0} yourself in the {1} contract. Finish it and you can look inside here."] =
            "Du baust {0} selbst im Auftrag „{1}“. Schließ ihn ab, dann kannst du hier hineinschauen.",
        ["Your build from the {0} lesson."] = "Dein Aufbau aus der Lektion „{0}“.",
        ["Your build from the {0} contract."] = "Dein Aufbau aus dem Auftrag „{0}“.",
        ["{0} came from the {1} lesson, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus der Lektion „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} came from the {1} contract, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus dem Auftrag „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} is a basic part with nothing to look inside."] = "{0} ist ein Grundbauteil, in das man nicht hineinschauen kann.",
        ["REG is a basic part, but this is how you could build one from 9 NANDs and the clock: two latches in a row, a master-slave flip-flop."] =
            "REG ist ein Grundbauteil, aber so könntest du eins aus 9 NANDs und dem Takt bauen: zwei Latches hintereinander, ein Master-Slave-Flipflop.",

        // ---- Lock reasons ----
        ["Finish the basics first."] = "Schließ zuerst die Grundlagen ab.",


        // ---- g-corner ----
        ["Yes"] = "Ja",
        ["No"] = "Nein",

        // ---- g-quads ----

        // ---- g-color ----

        // ---- checker (splash screen) ----
        ["This is the last lesson of the basics. Finish it and the contract board opens: real clients who pay up front."] =
            "Das ist die letzte Lektion der Grundlagen. Schaffst du sie, öffnet sich die Auftragstafel: echte Kunden, die im Voraus zahlen.",

        // ---------- ByteIO lesson guides ----------
        ["The moment of a press"] = "Der Moment eines Drucks",
        ["A button wired to an input reads 1 for as long as a finger holds it down, which can be dozens of ticks. Most of the time the computer only cares about the moment it went down: one press, one action."] =
            "Ein Taster an einem Eingang liest 1, solange ein Finger ihn hält, und das können Dutzende Takte sein. Meist interessiert den Computer nur der Moment, in dem er gedrückt wurde: ein Druck, eine Aktion.",
        ["That moment is a rising edge: the input is 1 now and was 0 on the tick before. Remember the last tick's value in a REG and compare."] =
            "Dieser Moment ist eine steigende Flanke: Der Eingang ist jetzt 1 und war im Takt davor 0. Merk dir den Wert des letzten Takts in einem REG und vergleiche.",
        ["Finish this lesson and the circuit becomes a part, EDGE, for every job that reacts to a press."] =
            "Schließ diese Lektion ab, und die Schaltung wird zum Bauteil EDGE, für jeden Auftrag, der auf einen Tastendruck reagiert.",
        ["A REG fed from IN shows on Q what IN was on the last tick."] =
            "Ein REG, das von IN gespeist wird, zeigt auf Q, was IN im letzten Takt war.",
        ["\"1 now and 0 before\" is one AND and one NOT."] = "„Jetzt 1 und vorher 0“ ist ein AND und ein NOT.",
        ["Step the clock by hand and watch RISE flash for a single tick."] =
            "Schalte den Takt von Hand weiter und sieh zu, wie RISE für einen einzigen Takt aufblitzt.",
        ["IN reads 0, 1, 1, 1 on four ticks. How many times is RISE 1?"] = "IN liest in vier Takten 0, 1, 1, 1. Wie oft ist RISE 1?",
        ["Once"] = "Einmal",
        ["Three times"] = "Dreimal",
        ["Never"] = "Nie",
        ["Only on the tick IN changes from 0 to 1. Holding it doesn't count again."] =
            "Nur in dem Takt, in dem IN von 0 auf 1 wechselt. Halten zählt nicht noch einmal.",
        ["None"] = "Keiner",
        ["What does the REG need to remember?"] = "Was muss sich das REG merken?",
        ["Comparing now with one tick ago is all an edge needs."] =
            "Eine Flanke braucht nur den Vergleich zwischen jetzt und einem Takt zuvor.",
        ["How long IN has been 1"] = "Wie lange IN schon 1 ist",
        ["What IN was on the last tick"] = "Was IN im letzten Takt war",
        ["How many presses there were"] = "Wie oft gedrückt wurde",
        ["Contacts that bounce"] = "Kontakte, die prellen",
        ["Inside a button, two bits of metal touch. They don't touch cleanly: for a moment they bounce, and the input reads 1, 0, 1, 0 before it settles. A computer fast enough to see that would count one press as several."] =
            "In einem Taster berühren sich zwei Metallstücke. Das passiert nicht sauber: Einen Moment lang prellen sie, und der Eingang liest 1, 0, 1, 0, bevor er sich beruhigt. Ein Computer, der schnell genug ist, das zu sehen, würde einen Druck mehrfach zählen.",
        ["A debouncer waits until the input has stopped changing. Here that means two ticks in a row with the same value. Only then does OUT follow it. A single flicker never reaches OUT."] =
            "Ein Entpreller wartet, bis sich der Eingang nicht mehr ändert. Hier heißt das: zwei Takte hintereinander mit demselben Wert. Erst dann folgt OUT. Ein einzelnes Flackern erreicht OUT nie.",
        ["Real debouncers wait a few milliseconds, which is many thousands of ticks, but the idea is exactly the same."] =
            "Echte Entpreller warten ein paar Millisekunden, also viele Tausend Takte, aber die Idee ist genau dieselbe.",
        ["You need two memories: what IN was on the last tick, and OUT itself."] =
            "Du brauchst zwei Speicher: was IN im letzten Takt war und OUT selbst.",
        ["IN agrees with its last value when XNOR of the two is 1."] =
            "IN stimmt mit seinem letzten Wert überein, wenn das XNOR der beiden 1 ist.",
        ["HOLD stores D only on ticks where LOAD is 1. That's what OUT needs."] =
            "HOLD speichert D nur in Takten, in denen LOAD 1 ist. Genau das braucht OUT.",
        ["OUT is 0. IN reads 1, then 0, then 1. Does OUT change?"] = "OUT ist 0. IN liest 1, dann 0, dann 1. Ändert sich OUT?",
        ["IN never reads the same on two ticks in a row, so it's still bouncing."] =
            "IN hat nie in zwei Takten hintereinander denselben Wert, es prellt also noch.",
        ["Yes, to 1"] = "Ja, auf 1",
        ["No, it stays 0"] = "Nein, es bleibt 0",
        ["IN reads 1 on two ticks in a row. When does OUT show 1?"] = "IN liest in zwei Takten hintereinander 1. Wann zeigt OUT 1?",
        ["OUT is stored in memory, so it shows the new value from the next tick."] =
            "OUT liegt im Speicher, also zeigt es den neuen Wert ab dem nächsten Takt.",
        ["On the second of those ticks"] = "Im zweiten dieser Takte",
        ["On the tick after"] = "Im Takt danach",
        ["Two ticks after"] = "Zwei Takte danach",
        ["From keys to a number"] = "Von Tasten zu einer Zahl",
        ["Four keys could each get their own wire into the processor, but a keyboard has a hundred keys. Instead an encoder turns \"which key\" into a number: four keys fit in two bits."] =
            "Vier Tasten könnten je eine eigene Leitung zum Prozessor bekommen, aber eine Tastatur hat hundert Tasten. Stattdessen macht ein Codierer aus „welche Taste“ eine Zahl: Vier Tasten passen in zwei Bits.",
        ["When two keys are down at once, something has to win. A priority encoder lets the highest-numbered key win."] =
            "Wenn zwei Tasten gleichzeitig gedrückt sind, muss eine gewinnen. Ein Prioritätscodierer lässt die Taste mit der höchsten Nummer gewinnen.",
        ["ANY tells the computer whether to look at the number at all: with no key down, C1 C0 is 0, just as it is for K0."] =
            "ANY sagt dem Computer, ob er die Zahl überhaupt beachten soll: Ist keine Taste gedrückt, ist C1 C0 gleich 0, genau wie bei K0.",
        ["C1 is 1 for keys 2 and 3."] = "C1 ist 1 für die Tasten 2 und 3.",
        ["C0 is 1 for key 3, and for key 1 only when key 2 isn't down."] =
            "C0 ist 1 für Taste 3, und für Taste 1 nur, wenn Taste 2 nicht gedrückt ist.",
        ["ANY is an OR of all four keys."] = "ANY ist ein OR aller vier Tasten.",
        ["K1 and K2 are both down. What is C1 C0?"] = "K1 und K2 sind beide gedrückt. Was ist C1 C0?",
        ["Key 2 is the higher one, and 2 is 10 in binary."] = "Taste 2 ist die höhere, und 2 ist 10 im Binärsystem.",
        ["Why does the encoder need ANY?"] = "Wozu braucht der Codierer ANY?",
        ["Both give C1 C0 = 00, so ANY is the only way to tell them apart."] =
            "Beide ergeben C1 C0 = 00, also kann man sie nur mit ANY unterscheiden.",
        ["To tell key 0 from no key at all"] = "Um Taste 0 von gar keiner Taste zu unterscheiden",
        ["To count the keys"] = "Um die Tasten zu zählen",
        ["To speed it up"] = "Damit er schneller wird",
        ["Scanning a keyboard"] = "Eine Tastatur abtasten",
        ["Eight keys would need eight wires. A keyboard matrix needs only six: the keys sit where 4 row wires cross 2 column wires, and a key joins its row and column when it's down."] =
            "Acht Tasten bräuchten acht Leitungen. Eine Tastenmatrix braucht nur sechs: Die Tasten sitzen dort, wo sich 4 Zeilenleitungen und 2 Spaltenleitungen kreuzen, und eine gedrückte Taste verbindet ihre Zeile mit ihrer Spalte.",
        ["To find out which key is down, power one row at a time and see which column lights up. A key that shows up on COL1 while ROW2 is powered must be the key in row 2, column 1."] =
            "Um herauszufinden, welche Taste gedrückt ist, versorg eine Zeile nach der anderen mit Strom und schau, welche Spalte aufleuchtet. Eine Taste, die auf COL1 erscheint, während ROW2 versorgt wird, muss die Taste in Zeile 2, Spalte 1 sein.",
        ["This is called scanning, and every keyboard does it many times a second. A counter picks the row, a decoder turns the row number into one powered row wire."] =
            "Das nennt man Abtasten (Scanning), und jede Tastatur macht das viele Male pro Sekunde. Ein Zähler wählt die Zeile, ein Decoder macht aus der Zeilennummer eine versorgte Zeilenleitung.",
        ["The test only feeds a column a 1 while the row of a pressed key is powered, just as a real keyboard would."] =
            "Der Test legt nur dann eine 1 auf eine Spalte, wenn die Zeile einer gedrückten Taste versorgt wird, genau wie eine echte Tastatur.",
        ["COUNT2 with EN tied to HIGH counts 0, 1, 2, 3 and round again on its own."] =
            "COUNT2 mit EN an HIGH zählt von allein 0, 1, 2, 3 und wieder von vorn.",
        ["ROW2 is 1 when the count is 2: Q1 AND NOT Q0."] = "ROW2 ist 1, wenn der Zählerstand 2 ist: Q1 AND NOT Q0.",
        ["K2 K1 is simply the count. K0 is COL1."] = "K2 K1 ist einfach der Zählerstand. K0 ist COL1.",
        ["ROW3 is powered and COL0 lights up. Which key is down?"] =
            "ROW3 wird versorgt und COL0 leuchtet auf. Welche Taste ist gedrückt?",
        ["Row 3, column 0: 3 × 2 + 0 = 6."] = "Zeile 3, Spalte 0: 3 × 2 + 0 = 6.",
        ["Key 3"] = "Taste 3",
        ["Key 6"] = "Taste 6",
        ["Key 7"] = "Taste 7",
        ["How many wires does a 16 × 8 matrix need for 128 keys?"] = "Wie viele Leitungen braucht eine 16 × 8-Matrix für 128 Tasten?",
        ["16 rows plus 8 columns. That's why keyboards scan."] = "16 Zeilen plus 8 Spalten. Deshalb tasten Tastaturen ab.",
        ["Dimming by blinking"] = "Dimmen durch Blinken",
        ["A digital output is either on or off. To dim an LED, switch it on and off faster than the eye can follow: on for half the time looks half as bright."] =
            "Ein digitaler Ausgang ist entweder an oder aus. Um eine LED zu dimmen, schalte sie schneller ein und aus, als das Auge folgen kann: Die Hälfte der Zeit an wirkt halb so hell.",
        ["This is pulse-width modulation, PWM. A counter runs round and round, and the LED is on while the count is below the brightness level."] =
            "Das ist Pulsweitenmodulation, PWM. Ein Zähler zählt immer wieder durch, und die LED ist an, solange der Zählerstand unter der Helligkeitsstufe liegt.",
        ["The same trick drives motors, speakers and the backlight of the screen you're reading."] =
            "Derselbe Trick steuert Motoren, Lautsprecher und die Hintergrundbeleuchtung des Bildschirms, auf dem du das hier liest.",
        ["COUNT2 with EN tied to HIGH gives the count."] = "COUNT2 mit EN an HIGH liefert den Zählerstand.",
        ["Count < L when L1 is 1 and the count's high bit is 0, or when the high bits are equal, L0 is 1 and the count's low bit is 0."] =
            "Zählerstand < L gilt, wenn L1 1 ist und das hohe Bit des Zählers 0, oder wenn die hohen Bits gleich sind, L0 1 ist und das niedrige Bit des Zählers 0.",
        ["The brightness is 2. On how many of every 4 ticks is the LED on?"] =
            "Die Helligkeit ist 2. In wie vielen von je 4 Takten ist die LED an?",
        ["Counts 0 and 1 are below 2."] = "Die Zählerstände 0 und 1 liegen unter 2.",
        ["Why does brightness 3 never light the LED on every tick?"] = "Warum leuchtet die LED bei Helligkeit 3 nie in jedem Takt?",
        ["With 2 bits, full brightness would need a level of 4."] = "Mit 2 Bits bräuchte volle Helligkeit die Stufe 4.",
        ["The count can be 3, and 3 is not less than 3"] = "Der Zähler kann 3 sein, und 3 ist nicht kleiner als 3",
        ["The counter skips 3"] = "Der Zähler überspringt die 3",
        ["LEDs need a rest"] = "LEDs brauchen eine Pause",
        ["Seven bars make a digit"] = "Sieben Balken ergeben eine Ziffer",
        ["The digits on clocks, ovens and pumps are built from seven bars, named A to G: A along the top, then clockwise B, C, D, E and F, and G across the middle."] =
            "Die Ziffern auf Uhren, Backöfen und Zapfsäulen bestehen aus sieben Balken namens A bis G: A oben, dann im Uhrzeigersinn B, C, D, E und F, und G quer durch die Mitte.",
        ["Each segment is its own truth table over D0 to D3. Look at the lesson's table one column at a time."] =
            "Jedes Segment ist eine eigene Wahrheitstabelle über D0 bis D3. Schau dir die Tabelle der Lektion Spalte für Spalte an.",
        ["Build one segment at a time and check its column in the table."] =
            "Bau ein Segment nach dem anderen und prüfe jeweils seine Spalte in der Tabelle.",
        ["Which segments light up for 1?"] = "Welche Segmente leuchten bei der 1?",
        ["1 is drawn with the two bars on the right."] = "Die 1 wird mit den beiden Balken rechts gezeichnet.",
        ["B and C"] = "B und C",
        ["E and F"] = "E und F",
        ["A and D"] = "A und D",
        ["Which digit lights all segments except G?"] = "Welche Ziffer lässt alle Segmente außer G leuchten?",
        ["0 is a ring: every bar except the middle one."] = "Die 0 ist ein Ring: jeder Balken außer dem mittleren.",
        ["Taking turns"] = "Abwechseln",
        ["A display with four digits would need 28 segment wires. Instead the digits share one set: the controller switches on one digit at a time and puts that digit's segments on the shared wires."] =
            "Eine Anzeige mit vier Ziffern bräuchte 28 Segmentleitungen. Stattdessen teilen sich die Ziffern einen Satz: Die Steuerung schaltet immer nur eine Ziffer ein und legt deren Segmente auf die gemeinsamen Leitungen.",
        ["It switches so fast that every digit looks lit all the time. This is called multiplexing."] =
            "Sie schaltet so schnell um, dass jede Ziffer die ganze Zeit zu leuchten scheint. Das nennt man Multiplexen.",
        ["Here there are two digits. DIG0 and DIG1 switch the digits on, and the segments show X while DIG0 is on and Y while DIG1 is on."] =
            "Hier gibt es zwei Ziffern. DIG0 und DIG1 schalten die Ziffern ein, und die Segmente zeigen X, solange DIG0 an ist, und Y, solange DIG1 an ist.",
        ["TOGGLE with T tied to HIGH flips on every tick."] = "TOGGLE mit T an HIGH kippt in jedem Takt.",
        ["Four MUXes pick X or Y, and your SEG7 draws whichever was picked."] =
            "Vier MUX wählen X oder Y, und dein SEG7 zeichnet, was gewählt wurde.",
        ["How many digits are lit at any one moment?"] = "Wie viele Ziffern leuchten in einem bestimmten Moment?",
        ["Only one, but the switching is too fast to see."] = "Nur eine, aber das Umschalten ist zu schnell, um es zu sehen.",
        ["Both"] = "Beide",
        ["A display has 8 digits sharing one set of segments. How long is each digit lit?"] =
            "Eine Anzeige hat 8 Ziffern, die sich einen Satz Segmente teilen. Wie lange leuchtet jede Ziffer?",
        ["They take turns, so each gets one slot in eight."] = "Sie wechseln sich ab, also bekommt jede einen von acht Zeitschlitzen.",
        ["All the time"] = "Die ganze Zeit",
        ["Half the time"] = "Die Hälfte der Zeit",
        ["An eighth of the time"] = "Ein Achtel der Zeit",
        ["Catching a flipped bit"] = "Ein gekipptes Bit erwischen",
        ["Wires are noisy. Now and then a bit flips on the way. A parity bit adds one extra bit to every message so the receiver can notice."] =
            "Leitungen rauschen. Ab und zu kippt unterwegs ein Bit. Ein Paritätsbit hängt an jede Nachricht ein zusätzliches Bit an, damit der Empfänger es merkt.",
        ["With even parity, the sender picks the extra bit so the total number of ones is even. If one bit flips on the way, the count turns odd and the receiver knows something went wrong."] =
            "Bei gerader Parität wählt der Sender das zusätzliche Bit so, dass die Gesamtzahl der Einsen gerade ist. Kippt unterwegs ein Bit, wird die Anzahl ungerade, und der Empfänger weiß, dass etwas schiefging.",
        ["XOR of all the bits is 1 exactly when an odd number of them are 1."] =
            "Das XOR aller Bits ist genau dann 1, wenn eine ungerade Anzahl davon 1 ist.",
        ["Three XORs are enough."] = "Drei XOR reichen.",
        ["The data is 1011. What is P?"] = "Die Daten sind 1011. Was ist P?",
        ["Three ones is odd, so P = 1 makes it four."] = "Drei Einsen sind ungerade, also macht P = 1 daraus vier.",
        ["Two bits flip on the way. Does parity notice?"] = "Unterwegs kippen zwei Bits. Merkt die Parität das?",
        ["Two flips keep the count even. Parity only catches an odd number of flips."] =
            "Zwei gekippte Bits lassen die Anzahl gerade. Parität erkennt nur eine ungerade Anzahl gekippter Bits.",
        ["Collecting bits"] = "Bits sammeln",
        ["A serial line sends one bit per tick down a single wire. To use the data, the receiver collects the bits until it has a whole number."] =
            "Eine serielle Leitung schickt ein Bit pro Takt über eine einzige Leitung. Um die Daten zu nutzen, sammelt der Empfänger die Bits, bis er eine ganze Zahl hat.",
        ["A shift register does that: a row of REGs, each passing its bit to the next on every tick. The newest bit is in Q0 and the oldest in Q3."] =
            "Das macht ein Schieberegister: eine Reihe von REGs, die ihr Bit in jedem Takt an das nächste weitergeben. Das neueste Bit steht in Q0, das älteste in Q3.",
        ["\"Serial in, parallel out\": one wire in, four wires out."] =
            "„Seriell rein, parallel raus“: eine Leitung rein, vier Leitungen raus.",
        ["Four REGs in a row: IN into the first, each Q into the next D."] =
            "Vier REGs in einer Reihe: IN in das erste, jedes Q in das nächste D.",
        ["IN reads 1, 0, 0, 0 on four ticks. Where is that 1 after the fourth tick?"] =
            "IN liest in vier Takten 1, 0, 0, 0. Wo ist diese 1 nach dem vierten Takt?",
        ["It moved up one place every tick: Q0, Q1, Q2, then Q3."] =
            "Sie ist in jedem Takt eine Stelle weitergerückt: Q0, Q1, Q2, dann Q3.",
        ["It's gone"] = "Sie ist weg",
        ["How many ticks does it take to collect 4 bits?"] = "Wie viele Takte dauert es, 4 Bits zu sammeln?",
        ["One bit arrives per tick."] = "Pro Takt kommt ein Bit an.",
        ["Sending bits one by one"] = "Bits einzeln senden",
        ["The sender does the opposite: it loads four bits at once, then pushes them out one per tick."] =
            "Der Sender macht das Gegenteil: Er lädt vier Bits auf einmal und schiebt sie dann eines pro Takt hinaus.",
        ["On a LOAD tick each REG takes its D input. On every other tick each REG takes the bit from the REG above it, so the bits move down toward OUT and the lowest bit leaves first."] =
            "In einem LOAD-Takt übernimmt jedes REG seinen D-Eingang. In jedem anderen Takt übernimmt jedes REG das Bit aus dem REG darüber, also rücken die Bits nach unten zu OUT, und das niedrigste Bit geht zuerst hinaus.",
        ["The top REG has nothing above it, so a 0 moves in. After four ticks the register is empty."] =
            "Über dem obersten REG ist nichts, also rückt eine 0 nach. Nach vier Takten ist das Register leer.",
        ["In front of each REG, a MUX with SEL = LOAD picks between shifting (A) and loading (B)."] =
            "Vor jedem REG wählt ein MUX mit SEL = LOAD zwischen Schieben (A) und Laden (B).",
        ["An input with nothing wired to it reads 0."] = "Ein Eingang ohne Leitung liest 0.",
        ["You load 1100 (D3 to D0). What comes out on the next four ticks?"] =
            "Du lädst 1100 (D3 bis D0). Was kommt in den nächsten vier Takten heraus?",
        ["D0 comes out first, then D1, D2 and D3."] = "D0 kommt zuerst heraus, dann D1, D2 und D3.",
        ["What does OUT show after all four bits are out?"] = "Was zeigt OUT, nachdem alle vier Bits draußen sind?",
        ["Zeros shifted in behind the data."] = "Hinter den Daten wurden Nullen nachgeschoben.",
        ["The last bit again"] = "Noch einmal das letzte Bit",
        ["A UART frame"] = "Ein UART-Rahmen",
        ["A UART (universal asynchronous receiver-transmitter) is the oldest trick in serial: printers, modems, GPS modules and debug ports all speak it."] =
            "Ein UART (Universal Asynchronous Receiver-Transmitter) ist der älteste Trick der seriellen Übertragung: Drucker, Modems, GPS-Module und Debug-Anschlüsse sprechen ihn alle.",
        ["The line rests at 1. To send, the transmitter pulls it to 0 for one tick, the start bit, so the receiver knows data is coming. Then it sends the data bits, lowest first, and finally returns to 1, the stop bit."] =
            "Die Leitung ruht auf 1. Zum Senden zieht der Sender sie einen Takt lang auf 0, das Startbit, damit der Empfänger weiß, dass Daten kommen. Dann sendet er die Datenbits, das niedrigste zuerst, und kehrt schließlich auf 1 zurück, das Stoppbit.",
        ["Your PISO4 shifts zeros in behind the data, but the line must rest at 1. Store the data inverted and invert the line back: those zeros then come out as ones."] =
            "Dein PISO4 schiebt hinter den Daten Nullen nach, aber die Leitung muss auf 1 ruhen. Speichere die Daten invertiert und invertiere die Leitung zurück: Dann kommen diese Nullen als Einsen heraus.",
        ["A REG remembers SEND, so on the next tick you know to send the start bit."] =
            "Ein REG merkt sich SEND, damit du im nächsten Takt weißt, dass das Startbit dran ist.",
        ["The line is 0 for the start bit OR for an inverted data bit that is 1: that's a NOR."] =
            "Die Leitung ist 0 beim Startbit OR bei einem invertierten Datenbit, das 1 ist: Das ist ein NOR.",
        ["PISO4's OUT changes on the tick after LOAD, one tick too early. A REG after it delays it by one."] =
            "Der OUT des PISO4 ändert sich im Takt nach LOAD, einen Takt zu früh. Ein REG dahinter verzögert ihn um einen Takt.",
        ["What does the line look like while nothing is being sent?"] = "Wie sieht die Leitung aus, solange nichts gesendet wird?",
        ["It rests at 1, so a start bit (0) stands out."] = "Sie ruht auf 1, also fällt ein Startbit (0) auf.",
        ["You send the number 6 (0110). What goes down the line, start to stop?"] =
            "Du sendest die Zahl 6 (0110). Was geht vom Start bis zum Stopp über die Leitung?",
        ["Start 0, then D0 = 0, D1 = 1, D2 = 1, D3 = 0, then the stop bit 1."] =
            "Start 0, dann D0 = 0, D1 = 1, D2 = 1, D3 = 0, dann das Stoppbit 1.",
        ["Listening on the line"] = "Auf der Leitung lauschen",
        ["The receiver watches the resting line. When it drops to 0, that's a start bit, and the next four ticks bring the data bits."] =
            "Der Empfänger beobachtet die ruhende Leitung. Fällt sie auf 0, ist das ein Startbit, und die nächsten vier Takte bringen die Datenbits.",
        ["While a frame is coming in, the receiver is busy and must not mistake a 0 data bit for a new start bit. A busy flag and a counter keep track."] =
            "Während ein Rahmen hereinkommt, ist der Empfänger belegt und darf ein Datenbit 0 nicht für ein neues Startbit halten. Ein Belegt-Flag und ein Zähler behalten den Überblick.",
        ["When the last data bit arrives, copy all four into HOLDs and raise READY so the processor knows a new number is waiting."] =
            "Wenn das letzte Datenbit ankommt, kopiere alle vier in HOLDs und setze READY, damit der Prozessor weiß, dass eine neue Zahl wartet.",
        ["busy goes to 1 on a 0 while idle, and back to 0 on the last data bit."] =
            "busy wird bei einer 0 im Ruhezustand 1 und beim letzten Datenbit wieder 0.",
        ["COUNT2 with EN = busy counts the data bits: the last one comes when the count is 3."] =
            "COUNT2 mit EN = busy zählt die Datenbits: Das letzte kommt beim Zählerstand 3.",
        ["On that tick, your shift register holds the first three bits and RX itself is the fourth."] =
            "In diesem Takt hält dein Schieberegister die ersten drei Bits, und RX selbst ist das vierte.",
        ["READY is just the \"last bit\" signal stored in a REG for one tick."] =
            "READY ist einfach das „letztes Bit“-Signal, einen Takt lang in einem REG gespeichert.",
        ["The line is idle and reads 0. What is that?"] = "Die Leitung ruht und liest 0. Was ist das?",
        ["An idle line rests at 1, so a 0 can only start a frame."] =
            "Eine ruhende Leitung liegt auf 1, also kann eine 0 nur einen Rahmen starten.",
        ["A data bit"] = "Ein Datenbit",
        ["A start bit"] = "Ein Startbit",
        ["The stop bit"] = "Das Stoppbit",
        ["During a frame, a data bit is 0. Should that start a new frame?"] =
            "Mitten in einem Rahmen ist ein Datenbit 0. Soll das einen neuen Rahmen starten?",
        ["That's why the receiver needs to know it's busy."] = "Deshalb muss der Empfänger wissen, dass er belegt ist.",
        ["Picking a device"] = "Ein Gerät auswählen",
        ["A processor shares one set of wires with all its devices. It picks the one it means with an address, and each device only listens when its own address comes up."] =
            "Ein Prozessor teilt sich einen Satz Leitungen mit all seinen Geräten. Er wählt das gemeinte mit einer Adresse aus, und jedes Gerät hört nur zu, wenn seine eigene Adresse dran ist.",
        ["A decoder turns the address into one wire per device. Each output is 1 for exactly one address, and only while EN says the processor is actually talking."] =
            "Ein Decoder macht aus der Adresse eine Leitung pro Gerät. Jeder Ausgang ist für genau eine Adresse 1, und nur solange EN sagt, dass der Prozessor tatsächlich spricht.",
        ["Your DEC2 is the same chip ByteMemory uses to pick a memory cell, so it fits on the same boards."] =
            "Dein DEC2 ist derselbe Chip, mit dem ByteMemory eine Speicherzelle auswählt, also passt er auf dieselben Platinen.",
        ["Y2 is A1 AND NOT A0 AND EN."] = "Y2 ist A1 AND NOT A0 AND EN.",
        ["Two NOTs and a pair of ANDs per output are enough."] = "Zwei NOT und ein Paar AND pro Ausgang reichen.",
        ["A1 A0 = 11 and EN = 1. Which output is 1?"] = "A1 A0 = 11 und EN = 1. Welcher Ausgang ist 1?",
        ["11 in binary is 3."] = "11 im Binärsystem ist 3.",
        ["EN = 0 and A1 A0 = 10. Which outputs are 1?"] = "EN = 0 und A1 A0 = 10. Welche Ausgänge sind 1?",
        ["Without EN, nobody is being addressed."] = "Ohne EN wird niemand angesprochen.",
        ["All of them"] = "Alle",
        ["An output port"] = "Ein Ausgabeport",
        ["When a processor runs an OUT instruction, it puts a port address on the address wires, the value on the data wires, and raises WR (write) for one tick."] =
            "Führt ein Prozessor einen OUT-Befehl aus, legt er eine Portadresse auf die Adressleitungen, den Wert auf die Datenleitungen und setzt WR (Schreiben) einen Takt lang auf 1.",
        ["The device at that port stores the value in a latch and keeps showing it, long after the processor has moved on. Every other device ignores the write."] =
            "Das Gerät an diesem Port speichert den Wert in einem Latch und zeigt ihn weiter an, lange nachdem der Prozessor weitergemacht hat. Alle anderen Geräte ignorieren den Schreibzugriff.",
        ["This is how your ByteCPU's OUT instruction would light lamps or a digit display."] =
            "So würde der OUT-Befehl deiner ByteCPU Lampen oder eine Ziffernanzeige leuchten lassen.",
        ["DEC2 with EN = WR gives a write signal for each port."] = "DEC2 mit EN = WR liefert ein Schreibsignal für jeden Port.",
        ["Four HOLDs load D0 to D3 when port 2's line is 1."] = "Vier HOLDs laden D0 bis D3, wenn die Leitung von Port 2 1 ist.",
        ["The processor writes to port 1. What happens to Q?"] = "Der Prozessor schreibt an Port 1. Was passiert mit Q?",
        ["Port 1 belongs to another device."] = "Port 1 gehört einem anderen Gerät.",
        ["It takes the new value"] = "Es übernimmt den neuen Wert",
        ["It keeps its value"] = "Es behält seinen Wert",
        ["Why does the port need memory?"] = "Warum braucht der Port Speicher?",
        ["The processor moves on right away, but the lamps must stay lit."] =
            "Der Prozessor macht sofort weiter, aber die Lampen müssen leuchten bleiben.",
        ["The data is only on the wires for one tick"] = "Die Daten liegen nur einen Takt lang auf den Leitungen",
        ["To slow the processor down"] = "Um den Prozessor auszubremsen",
        ["It doesn't"] = "Braucht er nicht",
        ["Polling or interrupts"] = "Polling oder Interrupts",
        ["A processor can find out about a key press in two ways. Polling: check the keyboard over and over, every few instructions. Easy, but most checks find nothing and waste time."] =
            "Ein Prozessor kann auf zwei Arten von einem Tastendruck erfahren. Polling: die Tastatur immer wieder abfragen, alle paar Befehle. Einfach, aber die meisten Abfragen finden nichts und verschwenden Zeit.",
        ["Interrupts: the device raises a request line, and the processor drops what it's doing to serve it. No time is wasted on empty checks."] =
            "Interrupts: Das Gerät setzt eine Anfrageleitung auf 1, und der Prozessor lässt alles stehen und liegen, um es zu bedienen. Keine Zeit geht für leere Abfragen verloren.",
        ["A request can be a short pulse, gone before the processor looks. So an interrupt flag catches the rising edge of REQ and holds it until the processor says ACK: \"seen it\"."] =
            "Eine Anfrage kann ein kurzer Impuls sein, der schon vorbei ist, bevor der Prozessor hinschaut. Darum fängt ein Interrupt-Flag die steigende Flanke von REQ und hält sie, bis der Prozessor ACK sagt: „Gesehen.“",
        ["Your EDGE part spots the rising edge."] = "Dein EDGE-Bauteil erkennt die steigende Flanke.",
        ["The flag is a REG: next = edge OR (flag AND NOT ACK)."] = "Das Flag ist ein REG: nächster Wert = Flanke OR (Flag AND NOT ACK).",
        ["Putting the edge first in the OR makes a new request beat ACK."] =
            "Steht die Flanke im OR, gewinnt eine neue Anfrage gegen ACK.",
        ["A processor checks a button 1000 times a second, and it's pressed once a minute. Which approach wastes more time?"] =
            "Ein Prozessor prüft einen Taster 1000-mal pro Sekunde, und der Taster wird einmal pro Minute gedrückt. Welcher Ansatz verschwendet mehr Zeit?",
        ["Almost every one of those checks finds nothing."] = "Fast jede dieser Abfragen findet nichts.",
        ["REQ pulses for one tick while the processor is busy. Is the request lost?"] =
            "REQ gibt einen Impuls von einem Takt, während der Prozessor beschäftigt ist. Geht die Anfrage verloren?",
        ["That's the whole point of the flag."] = "Genau dafür ist das Flag da.",
        ["No, the flag holds it"] = "Nein, das Flag hält sie fest",
        ["Who goes first?"] = "Wer ist zuerst dran?",
        ["A computer has many devices but its processor has one interrupt line. An interrupt controller collects all the requests, decides which one to serve first, and tells the processor which device it was: the vector."] =
            "Ein Computer hat viele Geräte, aber sein Prozessor nur eine Interrupt-Leitung. Ein Interrupt-Controller sammelt alle Anfragen, entscheidet, welche zuerst bedient wird, und sagt dem Prozessor, welches Gerät es war: den Vektor.",
        ["Masks let the processor ignore a device for a while, for example during a task that mustn't be interrupted. A masked flag stays set and counts again once its mask is back."] =
            "Mit Masken kann der Prozessor ein Gerät eine Weile ignorieren, etwa während einer Aufgabe, die nicht unterbrochen werden darf. Ein maskiertes Flag bleibt gesetzt und zählt wieder, sobald seine Maske wieder 1 ist.",
        ["When the processor answers with ACK, only the device it was told about is cleared. The other one keeps waiting its turn."] =
            "Antwortet der Prozessor mit ACK, wird nur das Flag des Geräts gelöscht, das ihm gemeldet wurde. Das andere wartet weiter, bis es dran ist.",
        ["Two IRQ parts hold the flags."] = "Zwei IRQ-Bauteile halten die Flags.",
        ["A flag counts when it's set AND its mask is 1."] = "Ein Flag zählt, wenn es gesetzt ist AND seine Maske 1 ist.",
        ["VEC is 1 when device 1 counts and device 0 doesn't."] = "VEC ist 1, wenn Gerät 1 zählt und Gerät 0 nicht.",
        ["Each IRQ's ACK is the processor's ACK AND \"VEC points at me\". A loop through an IRQ's memory is fine."] =
            "Das ACK jedes IRQ ist das ACK des Prozessors AND „VEC zeigt auf mich“. Eine Schleife durch den Speicher eines IRQ ist erlaubt.",
        ["Both devices request and both masks are 1. What is VEC?"] = "Beide Geräte fragen an, und beide Masken sind 1. Was ist VEC?",
        ["Device 0 goes first."] = "Gerät 0 ist zuerst dran.",
        ["Device 1's flag is set, but M1 is 0. What is INT?"] = "Das Flag von Gerät 1 ist gesetzt, aber M1 ist 0. Was ist INT?",
        ["A masked flag doesn't count until its mask is 1 again."] = "Ein maskiertes Flag zählt erst wieder, wenn seine Maske wieder 1 ist.",
        ["A decoder takes a 4-bit number and lights the right bars: 8 lights all seven, 1 only B and C."] =
            "Ein Decoder nimmt eine 4-Bit-Zahl und lässt die richtigen Balken leuchten: Die 8 lässt alle sieben leuchten, die 1 nur B und C.",
        ["Four bits can count to 15, but there are only ten digits. The rows for 10 to 15 are never tested, so you may pick whatever is simplest for them. That's why D3 alone tells 8 and 9 apart from the rest: no other digit has it."] =
            "Vier Bits zählen bis 15, aber es gibt nur zehn Ziffern. Die Zeilen für 10 bis 15 werden nie getestet, also darfst du für sie wählen, was am einfachsten ist. Deshalb unterscheidet D3 allein die 8 und die 9 vom Rest: Keine andere Ziffer hat es.",
        ["Segments that are on for most digits are easier to build as \"NOT one of the few where it's off\". Segment C is only off for 2."] =
            "Segmente, die bei den meisten Ziffern an sind, baust du leichter als „NOT eine der wenigen, bei denen es aus ist“. Segment C ist nur bei der 2 aus.",
        ["A segment that is on for 8 and 9 can simply OR in D3."] =
            "Ein Segment, das bei 8 und 9 an ist, kann D3 einfach per OR dazunehmen.",
        ["A MUX tree always works: a MUX on one bit splits a table into two smaller ones."] =
            "Ein MUX-Baum klappt immer: Ein MUX an einem Bit teilt eine Tabelle in zwei kleinere.",
    };
}
