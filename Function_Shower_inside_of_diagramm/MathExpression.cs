using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Function_Shower_inside_of_diagramm
{
    /// <summary>
    /// Wandelt einen eingetippten Funktionsterm in eine auswertbare Funktion um.
    /// Versteht echte Mathe-Zeichen (√ ∛ ∜ ² ³ π − · ÷), deutsche Namen (wurzel, betrag, ...)
    /// und die übliche Schreibweise (sqrt(x), x^(2/3)).
    /// Länge und Verschachtelung sind begrenzt, damit keine Eingabe die App lahmlegen kann.
    /// </summary>
    internal static class MathExpression
    {
        /// <summary>Längster erlaubter Term in Zeichen.</summary>
        public const int MaxInputLength = 200;

        /// <summary>Maximale Verschachtelungstiefe (Klammern, Potenzen, Vorzeichen).</summary>
        private const int MaxDepth = 50;

        /// <summary>Maximale Anzahl an Rechenknoten im Term.</summary>
        private const int MaxNodes = 400;

        private static readonly Dictionary<string, Func<double, double>> Functions =
            new Dictionary<string, Func<double, double>>(StringComparer.OrdinalIgnoreCase)
            {
                ["sqrt"] = v => v < 0 ? double.NaN : Math.Sqrt(v),
                ["wurzel"] = v => v < 0 ? double.NaN : Math.Sqrt(v),
                ["cbrt"] = v => Math.Cbrt(v),
                ["kubikwurzel"] = v => Math.Cbrt(v),
                ["viertewurzel"] = v => v < 0 ? double.NaN : Math.Sqrt(Math.Sqrt(v)),
                ["abs"] = v => Math.Abs(v),
                ["betrag"] = v => Math.Abs(v),
                ["sin"] = v => Math.Sin(v),
                ["sinus"] = v => Math.Sin(v),
                ["cos"] = v => Math.Cos(v),
                ["kosinus"] = v => Math.Cos(v),
                ["tan"] = v => Math.Tan(v),
                ["tangens"] = v => Math.Tan(v),
                ["asin"] = v => Math.Asin(v),
                ["acos"] = v => Math.Acos(v),
                ["atan"] = v => Math.Atan(v),
                ["sinh"] = v => Math.Sinh(v),
                ["cosh"] = v => Math.Cosh(v),
                ["tanh"] = v => Math.Tanh(v),
                ["ln"] = v => v <= 0 ? double.NaN : Math.Log(v),
                ["log"] = v => v <= 0 ? double.NaN : Math.Log10(v),
                ["exp"] = v => Math.Exp(v),
                ["floor"] = v => Math.Floor(v),
                ["ceil"] = v => Math.Ceiling(v),
                ["round"] = v => Math.Round(v),
                ["sign"] = v => Math.Sign(v),
            };

        /// <summary>Parst den Term und liefert f(x). Wirft ausschließlich FormatException bei Fehlern.</summary>
        public static Func<double, double> Parse(string input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input))
                throw new FormatException("Bitte eine Funktion eingeben, z. B. √(x) oder x².");

            if (input.Length > MaxInputLength)
                throw new FormatException($"Der Term ist zu lang (höchstens {MaxInputLength} Zeichen).");

            var parser = new Parser(Normalize(input));
            Func<double, double> function = parser.ParseExpression();
            parser.ExpectEnd();
            return function;
        }

        /// <summary>Zeigt einen Term mit echten Symbolen an (nur für die Anzeige, nicht zum Rechnen).</summary>
        public static string ToDisplay(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var builder = new StringBuilder(input.Length + 4);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (TryReplaceFunctionName(input, ref i, "viertewurzel", "∜", builder)) continue;
                if (TryReplaceFunctionName(input, ref i, "kubikwurzel", "∛", builder)) continue;
                if (TryReplaceFunctionName(input, ref i, "wurzel", "√", builder)) continue;
                if (TryReplaceFunctionName(input, ref i, "sqrt", "√", builder)) continue;
                if (TryReplaceFunctionName(input, ref i, "cbrt", "∛", builder)) continue;

                if (c == '^')
                {
                    int j = i + 1;
                    var digits = new StringBuilder();
                    while (j < input.Length && char.IsDigit(input[j]) && digits.Length < 3)
                    {
                        digits.Append(input[j]);
                        j++;
                    }

                    if (digits.Length > 0 && digits.Length <= 2)
                    {
                        string superscript = ToSuperscript(digits.ToString());
                        if (superscript.Length > 0)
                        {
                            builder.Append(superscript);
                            i = j - 1;
                            continue;
                        }
                    }
                }

                builder.Append(c switch
                {
                    '*' => '·',
                    '-' => '−',
                    _ => c,
                });
            }

            return builder.ToString();
        }

        private static bool TryReplaceFunctionName(string input, ref int index, string name, string symbol, StringBuilder builder)
        {
            if (index + name.Length > input.Length)
                return false;

            if (string.Compare(input, index, name, 0, name.Length, StringComparison.OrdinalIgnoreCase) != 0)
                return false;

            bool startOk = index == 0 || !char.IsLetter(input[index - 1]);
            int after = index + name.Length;
            bool endOk = after == input.Length || !char.IsLetterOrDigit(input[after]);
            if (!startOk || !endOk)
                return false;

            builder.Append(symbol);
            index = after - 1;
            return true;
        }

        /// <summary>Ersetzt Sonderzeichen durch normale Schreibweise, die der Parser versteht.</summary>
        private static string Normalize(string input)
        {
            var builder = new StringBuilder(input.Length + 8);

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                // ³√x und ⁴√x (Wurzel mit Index) direkt in Funktionen übersetzen
                if ((c == '\u00B3' || c == '\u2074') && i + 1 < input.Length && input[i + 1] == '\u221A')
                {
                    builder.Append(c == '\u00B3' ? "cbrt " : "viertewurzel ");
                    i++;
                    continue;
                }

                // Hochzahlen zusammenfassen: x¹² → x^12, x⁻¹ → x^-1
                if (TrySuperscript(c, out _))
                {
                    var power = new StringBuilder();
                    int j = i;
                    while (j < input.Length && TrySuperscript(input[j], out char plain))
                    {
                        power.Append(plain);
                        j++;
                    }

                    builder.Append('^').Append(power);
                    i = j - 1;
                    continue;
                }

                switch (c)
                {
                    case '\u221A': builder.Append("sqrt "); break;   // √
                    case '\u221B': builder.Append("cbrt "); break;   // ∛
                    case '\u221C': builder.Append("viertewurzel "); break;  // ∜
                    case '\u03C0': builder.Append("pi"); break;      // π
                    case '\u00B7':
                    case '\u00D7':
                    case '\u2219':
                    case '\u22C5': builder.Append('*'); break;       // · × ∙ ⋅
                    case '\u00F7':
                    case '\u2215':
                    case '\u2044': builder.Append('/'); break;       // ÷ ∕ ⁄
                    case '\u2212':
                    case '\u2013':
                    case '\u2014': builder.Append('-'); break;       // − – —
                    case ',': builder.Append('.'); break;            // Dezimalkomma
                    default: builder.Append(c); break;
                }
            }

            return builder.ToString();
        }

        private static bool TrySuperscript(char c, out char plain)
        {
            const string digits = "\u2070\u00B9\u00B2\u00B3\u2074\u2075\u2076\u2077\u2078\u2079"; // ⁰¹²³⁴⁵⁶⁷⁸⁹
            int index = digits.IndexOf(c);
            if (index >= 0)
            {
                plain = (char)('0' + index);
                return true;
            }

            switch (c)
            {
                case '\u207A': plain = '+'; return true; // ⁺
                case '\u207B': plain = '-'; return true; // ⁻
                case '\u207D': plain = '('; return true; // ⁽
                case '\u207E': plain = ')'; return true; // ⁾
                default: plain = c; return false;
            }
        }

        private static string ToSuperscript(string digits)
        {
            const string superscripts = "\u2070\u00B9\u00B2\u00B3\u2074\u2075\u2076\u2077\u2078\u2079";
            var builder = new StringBuilder(digits.Length);

            foreach (char c in digits)
            {
                int digit = c - '0';
                if (digit < 0 || digit > 9)
                    return string.Empty;
                builder.Append(superscripts[digit]);
            }

            return builder.ToString();
        }

        /// <summary>
        /// Potenz mit reellen Ergebnissen für ungerade Wurzeln aus negativen Zahlen
        /// (z. B. x^(1/3) oder x^(2/3) für x &lt; 0).
        /// </summary>
        private static double Power(double basis, double exponent)
        {
            double result = Math.Pow(basis, exponent);
            if (!double.IsNaN(result) || basis >= 0 || double.IsNaN(exponent))
                return result;

            // Negative Basis und gebrochener Exponent: Prüfen, ob der Nenner ungerade ist.
            if (Math.Abs(exponent) > 64)
                return double.NaN;

            for (int denominator = 2; denominator <= 64; denominator++)
            {
                double product = exponent * denominator;
                double rounded = Math.Round(product);
                if (Math.Abs(product - rounded) > 1e-9 || Math.Abs(rounded) > 1000)
                    continue;

                if (denominator % 2 == 0)
                    return double.NaN; // gerade Wurzel aus negativer Zahl ist nicht reell

                double magnitude = Math.Pow(-basis, exponent);
                if (double.IsNaN(magnitude) || double.IsInfinity(magnitude))
                    return magnitude;

                return (long)rounded % 2 == 0 ? magnitude : -magnitude;
            }

            return double.NaN;
        }

        private sealed class Parser
        {
            private readonly string _text;
            private int _position;
            private int _depth;
            private int _nodes;

            public Parser(string text)
            {
                _text = text;
            }

            public void ExpectEnd()
            {
                SkipWhitespace();
                if (_position < _text.Length)
                    throw new FormatException($"Unerwartetes Zeichen \"{_text[_position]}\" an Position {_position + 1}.");
            }

            /// <summary>Zählt Tiefe und Knoten mit, damit keine Eingabe den Parser sprengt.</summary>
            private void Enter()
            {
                if (++_depth > MaxDepth)
                    throw new FormatException("Der Term ist zu stark verschachtelt (zu viele Klammern oder ^).");

                if (++_nodes > MaxNodes)
                    throw new FormatException("Der Term besteht aus zu vielen Einzelteilen – bitte kürzer fassen.");
            }

            private void Leave()
            {
                _depth--;
            }

            private void SkipWhitespace()
            {
                while (_position < _text.Length && char.IsWhiteSpace(_text[_position]))
                    _position++;
            }

            private char Peek()
            {
                SkipWhitespace();
                return _position < _text.Length ? _text[_position] : '\0';
            }

            public Func<double, double> ParseExpression()
            {
                Enter();
                try
                {
                    Func<double, double> left = ParseTerm();

                    while (true)
                    {
                        char c = Peek();
                        if (c == '+')
                        {
                            _position++;
                            Func<double, double> l = left;
                            Func<double, double> r = ParseTerm();
                            left = x => l(x) + r(x);
                        }
                        else if (c == '-')
                        {
                            _position++;
                            Func<double, double> l = left;
                            Func<double, double> r = ParseTerm();
                            left = x => l(x) - r(x);
                        }
                        else
                        {
                            return left;
                        }
                    }
                }
                finally
                {
                    Leave();
                }
            }

            private Func<double, double> ParseTerm()
            {
                Func<double, double> left = ParseUnary();

                while (true)
                {
                    char c = Peek();
                    if (c == '*')
                    {
                        _position++;
                        Func<double, double> l = left;
                        Func<double, double> r = ParseUnary();
                        left = x => l(x) * r(x);
                    }
                    else if (c == '/')
                    {
                        _position++;
                        Func<double, double> l = left;
                        Func<double, double> r = ParseUnary();
                        left = x => l(x) / r(x);
                    }
                    else if (StartsPrimary(c))
                    {
                        // Implizite Multiplikation: 2x, 3(x+1), x sin(x), 3√(x)
                        Func<double, double> l = left;
                        Func<double, double> r = ParseUnary();
                        left = x => l(x) * r(x);
                    }
                    else
                    {
                        return left;
                    }
                }
            }

            private static bool StartsPrimary(char c)
            {
                // '|' gehört nicht dazu, weil es auch ein Betrag-Ende sein kann (z. B. |x|).
                return char.IsLetter(c) || char.IsDigit(c) || c == '.' || c == '(';
            }

            private Func<double, double> ParseUnary()
            {
                Enter();
                try
                {
                    char c = Peek();
                    if (c == '-')
                    {
                        _position++;
                        Func<double, double> operand = ParseUnary();
                        return x => -operand(x);
                    }

                    if (c == '+')
                    {
                        _position++;
                        return ParseUnary();
                    }

                    return ParsePower();
                }
                finally
                {
                    Leave();
                }
            }

            private Func<double, double> ParsePower()
            {
                Func<double, double> basis = ParsePrimary();
                if (Peek() == '^')
                {
                    _position++;
                    Func<double, double> exponent = ParseUnary();
                    Func<double, double> b = basis;
                    return x => Power(b(x), exponent(x));
                }

                return basis;
            }

            private Func<double, double> ParsePrimary()
            {
                char c = Peek();

                if (c == '\0')
                    throw new FormatException("Der Term endet zu früh – es fehlt eine Zahl oder ein x.");

                if (c == '(')
                {
                    _position++;
                    Func<double, double> inner = ParseExpression();
                    if (Peek() != ')')
                        throw new FormatException("Eine schließende Klammer ')' fehlt.");
                    _position++;
                    return inner;
                }

                if (c == '|')
                {
                    _position++;
                    Func<double, double> inner = ParseExpression();
                    if (Peek() != '|')
                        throw new FormatException("Ein schließendes '|' fehlt.");
                    _position++;
                    return x => Math.Abs(inner(x));
                }

                if (char.IsDigit(c) || c == '.')
                {
                    int start = _position;
                    while (_position < _text.Length && (char.IsDigit(_text[_position]) || _text[_position] == '.'))
                        _position++;

                    string number = _text.Substring(start, _position - start);
                    if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                        throw new FormatException($"\"{number}\" ist keine gültige Zahl.");

                    return _ => value;
                }

                if (char.IsLetter(c))
                {
                    int start = _position;
                    while (_position < _text.Length && char.IsLetter(_text[_position]))
                        _position++;

                    string name = _text.Substring(start, _position - start).ToLowerInvariant();

                    if (name == "x")
                        return value => value;
                    if (name == "pi")
                        return _ => Math.PI;
                    if (name == "e")
                        return _ => Math.E;

                    if (Functions.TryGetValue(name, out Func<double, double>? function))
                    {
                        Func<double, double> argument;
                        if (Peek() == '(')
                        {
                            _position++;
                            argument = ParseExpression();
                            if (Peek() != ')')
                                throw new FormatException($"Für {name}(...) fehlt die schließende Klammer ')'.");
                            _position++;
                        }
                        else
                        {
                            argument = ParseUnary();
                        }

                        return x => function(argument(x));
                    }

                    throw new FormatException(
                        $"\"{name}\" ist unbekannt. Erlaubt: x, Zahlen, + − × ÷ ^ ( ), √, ∛, |x| sowie sqrt, sin, cos, tan, ln, log, exp.");
                }

                throw new FormatException($"Unerwartetes Zeichen \"{c}\" an Position {_position + 1}.");
            }
        }
    }
}
