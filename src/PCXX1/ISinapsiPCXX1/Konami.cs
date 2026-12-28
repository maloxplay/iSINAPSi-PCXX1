using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class Konami
{
	public static readonly Keys[] Sequence;

	private int _pos;

	public bool Feed(Keys k)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		k = (Keys)((int)k & 0xFFFF);
		if ((int)k == (int)Sequence[_pos])
		{
			_pos++;
			if (_pos == Sequence.Length)
			{
				_pos = 0;
				return true;
			}
			return false;
		}
		_pos = (((int)k == (int)Sequence[0]) ? ((_pos < 2 || (int)Sequence[_pos - 1] != 38) ? 1 : 2) : 0);
		return false;
	}

	static Konami()
	{
		Sequence = new Keys[10]
		{
			Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left,
			Keys.Right, Keys.Left, Keys.Right, Keys.B, Keys.A
		};
	}
}
