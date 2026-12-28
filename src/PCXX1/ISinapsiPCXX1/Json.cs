using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ISinapsiPCXX1;

internal static class Json
{
	public sealed class JsonException : Exception
	{
		public JsonException(string msg, int pos)
			: base($"{msg} (carattere {pos + 1})")
		{
		}
	}

	private sealed class Parser
	{
		private readonly string _s;

		public int Pos;

		public bool End => Pos >= _s.Length;

		public Parser(string s)
		{
			_s = s;
			if (_s.Length > 0 && _s[0] == '\ufeff')
			{
				Pos = 1;
			}
		}

		public void Ws()
		{
			while (Pos < _s.Length && (_s[Pos] == ' ' || _s[Pos] == '\t' || _s[Pos] == '\r' || _s[Pos] == '\n'))
			{
				Pos++;
			}
		}

		public object? Value(int depth)
		{
			if (depth > 64)
			{
				throw new JsonException("annidamento troppo profondo", Pos);
			}
			if (End)
			{
				throw new JsonException("fine del testo inattesa", Pos);
			}
			char c = _s[Pos];
			switch (c)
			{
			case '{':
				return Obj(depth);
			case '[':
				return Arr(depth);
			case '"':
				return Str();
			case 't':
				Lit("true");
				return true;
			case 'f':
				Lit("false");
				return false;
			case 'n':
				Lit("null");
				return null;
			default:
				switch (c)
				{
				case '-':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					return Num();
				default:
					throw new JsonException($"carattere inatteso '{c}'", Pos);
				}
			}
		}

		private void Lit(string w)
		{
			if (string.CompareOrdinal(_s, Pos, w, 0, w.Length) != 0)
			{
				throw new JsonException("valore non valido", Pos);
			}
			Pos += w.Length;
		}

		private Dictionary<string, object?> Obj(int depth)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			Pos++;
			Ws();
			if (!End && _s[Pos] == '}')
			{
				Pos++;
				return dictionary;
			}
			while (true)
			{
				Ws();
				if (End || _s[Pos] != '"')
				{
					throw new JsonException("attesa una chiave tra virgolette", Pos);
				}
				string text = Str();
				Ws();
				if (End || _s[Pos] != ':')
				{
					throw new JsonException("atteso ':'", Pos);
				}
				Pos++;
				Ws();
				if (dictionary.ContainsKey(text))
				{
					throw new JsonException("chiave ripetuta \"" + text + "\"", Pos);
				}
				dictionary[text] = Value(depth + 1);
				Ws();
				if (End)
				{
					throw new JsonException("oggetto non chiuso", Pos);
				}
				if (_s[Pos] != ',')
				{
					break;
				}
				Pos++;
			}
			if (_s[Pos] == '}')
			{
				Pos++;
				return dictionary;
			}
			throw new JsonException("atteso ',' o '}'", Pos);
		}

		private List<object?> Arr(int depth)
		{
			List<object> list = new List<object>();
			Pos++;
			Ws();
			if (!End && _s[Pos] == ']')
			{
				Pos++;
				return list;
			}
			while (true)
			{
				Ws();
				list.Add(Value(depth + 1));
				Ws();
				if (End)
				{
					throw new JsonException("array non chiuso", Pos);
				}
				if (_s[Pos] != ',')
				{
					break;
				}
				Pos++;
			}
			if (_s[Pos] == ']')
			{
				Pos++;
				return list;
			}
			throw new JsonException("atteso ',' o ']'", Pos);
		}

		private string Str()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Pos++;
			while (true)
			{
				if (End)
				{
					throw new JsonException("stringa non chiusa", Pos);
				}
				char c = _s[Pos++];
				if (c == '"')
				{
					return stringBuilder.ToString();
				}
				if (c < ' ')
				{
					throw new JsonException("carattere di controllo nella stringa", Pos - 1);
				}
				if (c != '\\')
				{
					stringBuilder.Append(c);
					continue;
				}
				if (End)
				{
					break;
				}
				char c2 = _s[Pos++];
				switch (c2)
				{
				case '"':
					stringBuilder.Append('"');
					break;
				case '\\':
					stringBuilder.Append('\\');
					break;
				case '/':
					stringBuilder.Append('/');
					break;
				case 'b':
					stringBuilder.Append('\b');
					break;
				case 'f':
					stringBuilder.Append('\f');
					break;
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				case 't':
					stringBuilder.Append('\t');
					break;
				case 'u':
				{
					if (Pos + 4 > _s.Length || !int.TryParse(_s.Substring(Pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
					{
						throw new JsonException("escape \\u non valido", Pos);
					}
					stringBuilder.Append((char)result);
					Pos += 4;
					break;
				}
				default:
					throw new JsonException($"escape non valido '\\{c2}'", Pos - 1);
				}
			}
			throw new JsonException("sequenza di escape incompleta", Pos);
		}

		private double Num()
		{
			int pos = Pos;
			if (_s[Pos] == '-')
			{
				Pos++;
			}
			while (Pos < _s.Length && "0123456789.eE+-".IndexOf(_s[Pos]) >= 0)
			{
				Pos++;
			}
			string text = _s.Substring(pos, Pos - pos);
			if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				throw new JsonException("numero non valido '" + text + "'", pos);
			}
			return result;
		}
	}

	public static object? Parse(string text)
	{
		Parser parser = new Parser(text ?? "");
		parser.Ws();
		object? result = parser.Value(0);
		parser.Ws();
		if (!parser.End)
		{
			throw new JsonException("testo in più dopo il valore JSON", parser.Pos);
		}
		return result;
	}

	public static string Serialize(object? value, bool indent = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Write(stringBuilder, value, indent, 0);
		return stringBuilder.ToString();
	}

	private static void Nl(StringBuilder sb, bool indent, int level)
	{
		if (indent)
		{
			sb.Append('\n').Append(' ', level * 2);
		}
	}

	private static void Write(StringBuilder sb, object? v, bool indent, int level)
	{
		if (v != null)
		{
			if (!(v is string s))
			{
				if (!(v is bool flag))
				{
					if (!(v is DateTime dateTime))
					{
						if (!(v is DateTimeOffset dateTimeOffset))
						{
							if (!(v is double d))
							{
								if (!(v is float num))
								{
									if (!(v is int) && !(v is long) && !(v is short) && !(v is byte) && !(v is uint) && !(v is ulong) && !(v is ushort) && !(v is sbyte) && !(v is decimal))
									{
										if (!(v is Enum @enum))
										{
											if (!(v is IDictionary dictionary))
											{
												if (v is IEnumerable enumerable)
												{
													List<object> list = new List<object>();
													foreach (object item in enumerable)
													{
														list.Add(item);
													}
													if (list.Count == 0)
													{
														sb.Append("[]");
														return;
													}
													sb.Append('[');
													for (int i = 0; i < list.Count; i++)
													{
														if (i > 0)
														{
															sb.Append(',');
														}
														Nl(sb, indent, level + 1);
														Write(sb, list[i], indent, level + 1);
													}
													Nl(sb, indent, level);
													sb.Append(']');
												}
												else
												{
													Quote(sb, Convert.ToString(v, CultureInfo.InvariantCulture) ?? "");
												}
												return;
											}
											if (dictionary.Count == 0)
											{
												sb.Append("{}");
												return;
											}
											sb.Append('{');
											bool flag2 = true;
											foreach (DictionaryEntry item2 in dictionary)
											{
												if (!flag2)
												{
													sb.Append(',');
												}
												flag2 = false;
												Nl(sb, indent, level + 1);
												Quote(sb, Convert.ToString(item2.Key, CultureInfo.InvariantCulture) ?? "");
												sb.Append(indent ? ": " : ":");
												Write(sb, item2.Value, indent, level + 1);
											}
											Nl(sb, indent, level);
											sb.Append('}');
										}
										else
										{
											Quote(sb, @enum.ToString());
										}
									}
									else
									{
										sb.Append(Convert.ToString(v, CultureInfo.InvariantCulture));
									}
								}
								else
								{
									sb.Append(num.ToString("R", CultureInfo.InvariantCulture));
								}
							}
							else
							{
								sb.Append((double.IsNaN(d) || double.IsInfinity(d)) ? "null" : d.ToString("R", CultureInfo.InvariantCulture));
							}
						}
						else
						{
							Quote(sb, dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture));
						}
					}
					else
					{
						Quote(sb, dateTime.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture));
					}
				}
				else
				{
					sb.Append(flag ? "true" : "false");
				}
			}
			else
			{
				Quote(sb, s);
			}
		}
		else
		{
			sb.Append("null");
		}
	}

	public static void Quote(StringBuilder sb, string s)
	{
		sb.Append('"');
		foreach (char c in s)
		{
			switch (c)
			{
			case '"':
				sb.Append("\\\"");
				continue;
			case '\\':
				sb.Append("\\\\");
				continue;
			case '\n':
				sb.Append("\\n");
				continue;
			case '\r':
				sb.Append("\\r");
				continue;
			case '\t':
				sb.Append("\\t");
				continue;
			case '\b':
				sb.Append("\\b");
				continue;
			case '\f':
				sb.Append("\\f");
				continue;
			}
			if (c < ' ' || c == '\u2028' || c == '\u2029')
			{
				StringBuilder stringBuilder = sb.Append("\\u");
				int num = c;
				stringBuilder.Append(num.ToString("x4", CultureInfo.InvariantCulture));
			}
			else
			{
				sb.Append(c);
			}
		}
		sb.Append('"');
	}

	public static Dictionary<string, object?>? Obj(object? o)
	{
		return o as Dictionary<string, object>;
	}

	public static List<object?>? Arr(object? o)
	{
		return o as List<object>;
	}

	public static string? Str(Dictionary<string, object?>? d, string key)
	{
		if (d == null || !d.TryGetValue(key, out object value) || !(value is string result))
		{
			return null;
		}
		return result;
	}

	public static bool? Bool(Dictionary<string, object?>? d, string key)
	{
		if (d == null || !d.TryGetValue(key, out object value) || !(value is bool))
		{
			return null;
		}
		return (bool)value;
	}

	public static double? Num(Dictionary<string, object?>? d, string key)
	{
		if (d == null || !d.TryGetValue(key, out object value) || !(value is double))
		{
			return null;
		}
		return (double)value;
	}

	public static List<string> StrList(Dictionary<string, object?>? d, string key)
	{
		List<string> list = new List<string>();
		if (d == null || !d.TryGetValue(key, out object value) || value == null)
		{
			return list;
		}
		if (value is string text)
		{
			string[] array = text.Split(new char[1] { ',' });
			foreach (string text2 in array)
			{
				if (text2.Trim().Length > 0)
				{
					list.Add(text2.Trim());
				}
			}
		}
		else if (value is List<object> list2)
		{
			foreach (object item in list2)
			{
				if (item is string text3 && text3.Trim().Length > 0)
				{
					list.Add(text3.Trim());
				}
			}
		}
		return list;
	}
}
