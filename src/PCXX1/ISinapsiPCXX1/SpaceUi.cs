using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal static class SpaceUi
{
	public static void StyleGrid(DataGridView g)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		((Control)g).Dock = (DockStyle)5;
		g.AllowUserToAddRows = false;
		g.AllowUserToDeleteRows = false;
		g.AllowUserToResizeRows = false;
		g.RowHeadersVisible = false;
		g.SelectionMode = (DataGridViewSelectionMode)1;
		g.MultiSelect = false;
		g.BackgroundColor = Theme.BgApp;
		g.GridColor = Theme.BorderDim;
		g.BorderStyle = (BorderStyle)0;
		g.EnableHeadersVisualStyles = false;
		g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgPanel,
			ForeColor = Theme.Accent,
			SelectionBackColor = Theme.BgPanel,
			SelectionForeColor = Theme.Accent,
			Font = new Font("Segoe UI Semibold", 9.5f)
		};
		g.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		g.ColumnHeadersHeight = 30;
		g.DefaultCellStyle = new DataGridViewCellStyle
		{
			Font = new Font("Segoe UI", 9.5f),
			BackColor = Theme.BgInput,
			ForeColor = Theme.Text,
			SelectionBackColor = Theme.BgButtonDown,
			SelectionForeColor = Color.White
		};
		g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
		{
			BackColor = Theme.BgPanel
		};
		g.RowTemplate.Height = 24;
	}

	public static Label Lbl(string t, Color? c = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		return new Label
		{
			Text = t,
			AutoSize = true,
			ForeColor = (c ?? Theme.TextDim),
			Margin = new Padding(0, 9, 8, 0)
		};
	}

	public static Button Btn(Form f, string t, int w, Func<Task> a, bool danger = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Func<Task> a2 = a;
		Form f2 = f;
		Button obj = Theme.Button(t, w, 32, danger);
		((Control)obj).Margin = new Padding(0, 0, 6, 0);
		((Control)obj).Click += async delegate
		{
			try
			{
				await a2();
			}
			catch (Exception ex)
			{
				MessageBox.Show((IWin32Window)(object)f2, ex.Message, ((Control)f2).Text, (MessageBoxButtons)0, (MessageBoxIcon)48);
			}
		};
		return obj;
	}

	public static void ShowInExplorer(string path)
	{
		try
		{
			Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"")
			{
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

	public static bool Confirm(IWin32Window owner, string msg, string title)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		return (int)MessageBox.Show(owner, msg + "\n\nATTENZIONE: operazione eseguita sotto la tua responsabilità. Assicurati di avere un backup dei dati importanti prima di continuare.", title, (MessageBoxButtons)4, (MessageBoxIcon)48, (MessageBoxDefaultButton)256) == 6;
	}

	public static List<string> Drives()
	{
		List<string> list = new List<string>();
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			try
			{
				if (driveInfo.IsReady && (driveInfo.DriveType == DriveType.Fixed || driveInfo.DriveType == DriveType.Network || driveInfo.DriveType == DriveType.Removable))
				{
					string text = ((driveInfo.DriveType == DriveType.Network) ? "rete" : ((driveInfo.DriveType == DriveType.Removable) ? "rimovibile" : "locale"));
					list.Add(driveInfo.Name + "   (" + text + ", " + SpaceScanner.Human(driveInfo.AvailableFreeSpace) + " liberi su " + SpaceScanner.Human(driveInfo.TotalSize) + ")");
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public static string PathOf(string comboText)
	{
		string text = comboText.Trim();
		int num = text.IndexOf("   (");
		return ((num > 0) ? text.Substring(0, num) : text).Trim();
	}
}
