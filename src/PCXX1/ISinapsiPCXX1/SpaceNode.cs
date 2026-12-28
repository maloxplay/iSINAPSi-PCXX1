using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ISinapsiPCXX1;

internal sealed class SpaceNode
{
	[CompilerGenerated]
	private sealed class _003CAllFiles_003Ed__12 : IEnumerable<SpaceNode>, IEnumerable, IEnumerator<SpaceNode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private SpaceNode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public SpaceNode _003C_003E4__this;

		private Stack<SpaceNode> _003Cst_003E5__2;

		SpaceNode IEnumerator<SpaceNode>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CAllFiles_003Ed__12(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cst_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			SpaceNode item = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cst_003E5__2 = new Stack<SpaceNode>();
				_003Cst_003E5__2.Push(item);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			while (_003Cst_003E5__2.Count > 0)
			{
				SpaceNode spaceNode = _003Cst_003E5__2.Pop();
				if (!spaceNode.IsDir)
				{
					_003C_003E2__current = spaceNode;
					_003C_003E1__state = 1;
					return true;
				}
				foreach (SpaceNode child in spaceNode.Children)
				{
					_003Cst_003E5__2.Push(child);
				}
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<SpaceNode> IEnumerable<SpaceNode>.GetEnumerator()
		{
			_003CAllFiles_003Ed__12 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CAllFiles_003Ed__12(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<SpaceNode>)this).GetEnumerator();
		}
	}

	public string Name = "";

	public string Path = "";

	public string Ext = "";

	public bool IsDir;

	public long Size;

	public long Files;

	public DateTime Modified;

	public bool Denied;

	public bool Link;

	public bool NotScanned;

	public SpaceNode? Parent;

	public List<SpaceNode> Children = new List<SpaceNode>();

	[IteratorStateMachine(typeof(_003CAllFiles_003Ed__12))]
	public IEnumerable<SpaceNode> AllFiles()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CAllFiles_003Ed__12(-2)
		{
			_003C_003E4__this = this
		};
	}
}
