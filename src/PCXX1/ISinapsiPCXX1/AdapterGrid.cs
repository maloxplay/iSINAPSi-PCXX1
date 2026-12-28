using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class AdapterGrid : DataGridView
{
	private readonly Timer _timer = new Timer
	{
		Interval = 5000
	};

	private bool _reading;

	private bool _subscribed;

	public List<NetAdapters.Info> Items { get; private set; } = new List<NetAdapters.Info>();


	public NetAdapters.Info? Selected
	{
		get
		{
			if (((DataGridView)this).CurrentRow == null || ((DataGridViewBand)((DataGridView)this).CurrentRow).Index >= Items.Count)
			{
				return null;
			}
			return Items[((DataGridViewBand)((DataGridView)this).CurrentRow).Index];
		}
	}

	public event Action? SelectionInfoChanged;

	public AdapterGrid()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		((DataGridView)this).AllowUserToAddRows = false;
		((DataGridView)this).AllowUserToDeleteRows = false;
		((DataGridView)this).AllowUserToResizeRows = false;
		((DataGridView)this).ReadOnly = true;
		((DataGridView)this).MultiSelect = false;
		((DataGridView)this).RowHeadersVisible = false;
		((DataGridView)this).SelectionMode = (DataGridViewSelectionMode)1;
		((DataGridView)this).BorderStyle = (BorderStyle)0;
		((DataGridView)this).BackgroundColor = Theme.BgInput;
		((DataGridView)this).GridColor = Theme.BgPanel;
		((DataGridView)this).EnableHeadersVisualStyles = false;
		((DataGridView)this).ColumnHeadersDefaultCellStyle.BackColor = Theme.BgPanel;
		((DataGridView)this).ColumnHeadersDefaultCellStyle.ForeColor = Theme.Accent;
		((DataGridView)this).ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.BgPanel;
		((DataGridView)this).DefaultCellStyle.BackColor = Theme.BgInput;
		((DataGridView)this).DefaultCellStyle.ForeColor = Theme.Text;
		((DataGridView)this).DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 58, 95);
		((DataGridView)this).DefaultCellStyle.SelectionForeColor = Color.White;
		((DataGridView)this).ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		((DataGridView)this).ColumnHeadersHeight = 26;
		((DataGridView)this).RowTemplate.Height = 26;
		((Control)this).Font = new Font("Segoe UI", 9f);
		((DataGridView)this).Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
		{
			Name = "ico",
			HeaderText = "",
			Width = 30
		});
		((DataGridView)this).Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
		{
			Name = "stato",
			HeaderText = "Stato",
			Width = 168
		});
		((DataGridView)this).Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
		{
			Name = "nome",
			HeaderText = "Scheda",
			Width = 104
		});
		((DataGridView)this).Columns.Add((DataGridViewColumn)new DataGridViewTextBoxColumn
		{
			Name = "ip",
			HeaderText = "IPv4",
			AutoSizeMode = (DataGridViewAutoSizeColumnMode)16
		});
		foreach (DataGridViewColumn item in (BaseCollection)((DataGridView)this).Columns)
		{
			item.SortMode = (DataGridViewColumnSortMode)0;
		}
		((DataGridView)this).CellPainting += new DataGridViewCellPaintingEventHandler(OnCellPainting);
		((DataGridView)this).SelectionChanged += delegate
		{
			this.SelectionInfoChanged?.Invoke();
		};
		((DataGridView)this).CellToolTipTextNeeded += (DataGridViewCellToolTipTextNeededEventHandler)delegate(object s, DataGridViewCellToolTipTextNeededEventArgs e)
		{
			if (((DataGridViewCellEventArgs)e).RowIndex >= 0 && ((DataGridViewCellEventArgs)e).RowIndex < Items.Count)
			{
				NetAdapters.Info info = Items[((DataGridViewCellEventArgs)e).RowIndex];
				e.ToolTipText = info.Name + " - " + info.Desc + "\nStato: " + NetAdapters.Label(info.State) + (info.InUse ? " (in uso)" : "") + "\nMAC: " + info.Mac + "  Velocità: " + ((info.Speed == "") ? "-" : info.Speed) + "\nIPv4: " + ((info.Ip == "") ? "-" : (info.Ip + "/" + info.Prefix)) + "  Gateway: " + ((info.Gateway == "") ? "-" : info.Gateway) + "\nDNS: " + ((info.Dns == "") ? "-" : info.Dns) + "  DHCP: " + (info.Dhcp ? "sì" : "no");
			}
		};
		_timer.Tick += delegate
		{
			RefreshNow();
		};
		((Control)this).VisibleChanged += delegate
		{
			if (((Control)this).Visible && ((Control)this).Parent != null && !DesignMode)
			{
				Start();
			}
			else
			{
				_timer.Stop();
			}
		};
		((Component)this).Disposed += delegate
		{
			_timer.Stop();
			Unsubscribe();
		};
	}

	private void Start()
	{
		if (!_subscribed)
		{
			NetworkChange.NetworkAddressChanged += OnNetChange;
			NetworkChange.NetworkAvailabilityChanged += OnNetAvail;
			_subscribed = true;
		}
		RefreshNow();
		_timer.Start();
	}

	private void Unsubscribe()
	{
		if (_subscribed)
		{
			NetworkChange.NetworkAddressChanged -= OnNetChange;
			NetworkChange.NetworkAvailabilityChanged -= OnNetAvail;
			_subscribed = false;
		}
	}

	private void OnNetChange(object? s, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		try
		{
			if (((Control)this).IsHandleCreated)
			{
				((Control)this).BeginInvoke((Delegate)new MethodInvoker(RefreshNow));
			}
		}
		catch
		{
		}
	}

	private void OnNetAvail(object? s, NetworkAvailabilityEventArgs e)
	{
		OnNetChange(s, e);
	}

	public async void RefreshNow()
	{
		if (_reading)
		{
			return;
		}
		_reading = true;
		try
		{
			List<NetAdapters.Info> items = await Task.Run(() => NetAdapters.Read());
			if (!((Control)this).IsDisposed)
			{
				SetItems(items);
			}
		}
		catch
		{
		}
		finally
		{
			_reading = false;
		}
	}

	internal void SetItems(List<NetAdapters.Info> list)
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		string sel = Selected?.Guid;
		bool num = list.Count == Items.Count && list.Zip(Items, (NetAdapters.Info a, NetAdapters.Info b) => a.Guid == b.Guid && a.State == b.State && a.Ip == b.Ip && a.InUse == b.InUse).All((bool x) => x);
		Items = list;
		if (num && ((DataGridView)this).Rows.Count == list.Count)
		{
			((Control)this).Invalidate();
			return;
		}
		((DataGridView)this).Rows.Clear();
		foreach (NetAdapters.Info item in list)
		{
			int num2 = ((DataGridView)this).Rows.Add(new object[4]
			{
				"",
				NetAdapters.Symbol(item.State) + " " + NetAdapters.Label(item.State) + (item.InUse ? " · in uso" : ""),
				item.Name,
				(item.State == NetAdapters.State.Attiva || item.State == NetAdapters.State.Apipa) ? item.Detail : ((item.State == NetAdapters.State.Disattivata) ? "—" : "nessun indirizzo")
			});
			DataGridViewRow val = ((DataGridView)this).Rows[num2];
			bool flag = item.State == NetAdapters.State.Disattivata;
			((DataGridViewBand)val).DefaultCellStyle.ForeColor = (flag ? Color.FromArgb(100, 116, 139) : Theme.Text);
			((DataGridViewBand)val).DefaultCellStyle.BackColor = (flag ? Color.FromArgb(13, 20, 34) : Theme.BgInput);
			val.Cells[1].Style.ForeColor = NetAdapters.ColorOf(item.State);
			if (flag)
			{
				((DataGridViewBand)val).DefaultCellStyle.Font = new Font(((Control)this).Font, (FontStyle)2);
			}
		}
		int num3 = ((sel == null) ? list.FindIndex((NetAdapters.Info a) => a.InUse) : list.FindIndex((NetAdapters.Info a) => a.Guid == sel));
		if (num3 < 0 && list.Count > 0)
		{
			num3 = 0;
		}
		if (num3 >= 0)
		{
			((DataGridView)this).CurrentCell = ((DataGridView)this).Rows[num3].Cells[1];
			((DataGridViewBand)((DataGridView)this).Rows[num3]).Selected = true;
		}
		this.SelectionInfoChanged?.Invoke();
	}

	private void OnCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		if (e.RowIndex < 0 || e.ColumnIndex != 0 || e.RowIndex >= Items.Count)
		{
			return;
		}
		e.Paint(e.CellBounds, (DataGridViewPaintParts)65);
		NetAdapters.Info info = Items[e.RowIndex];
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = (SmoothingMode)4;
		Color color = NetAdapters.ColorOf(info.State);
		Rectangle cellBounds = e.CellBounds;
		int num = cellBounds.X + 7;
		int num2 = cellBounds.Y + 6;
		Pen val = new Pen(color, 1.6f);
		try
		{
			graphics.DrawRectangle(val, num, num2, 14, 9);
			graphics.DrawLine(val, num + 7, num2 + 9, num + 7, num2 + 13);
			graphics.DrawLine(val, num + 3, num2 + 13, num + 11, num2 + 13);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (info.State == NetAdapters.State.Disattivata)
		{
			Pen val2 = new Pen(Theme.Err, 2f);
			try
			{
				graphics.DrawLine(val2, num - 2, num2 + 15, num + 16, num2 - 2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		((HandledEventArgs)(object)e).Handled = true;
	}
}
