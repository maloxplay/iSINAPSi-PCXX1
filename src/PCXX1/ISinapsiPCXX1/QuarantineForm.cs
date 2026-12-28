using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class QuarantineForm : Form
{
	private readonly ListBox _sessions = new ListBox { Dock = DockStyle.Left, Width = 240, BackColor = Theme.BgInput, ForeColor = Theme.Text };
	private readonly ListView _items = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, BackColor = Theme.BgInput, ForeColor = Theme.Text };
	private readonly TextBox _root = Theme.Input(420);
	private readonly ProgressPanel _prog = new ProgressPanel();
	private QuarantineManifest? _current;

	public QuarantineForm(string? root = null)
	{
		Text = "Ripristina da Quarantena - " + AppPaths.ProductName;
		StartPosition = FormStartPosition.CenterParent;
		Size = new Size(980, 620);
		MinimumSize = new Size(800, 500);
		BackColor = Theme.BgApp;
		ForeColor = Theme.Text;
		Font = new Font("Segoe UI", 9.5f);
		AutoScaleMode = AutoScaleMode.Dpi;

		Panel top = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(10) };
		_root.Text = root ?? QuarantineStore.DefaultRoot();
		_root.Location = new Point(10, 10);
		Button browse = Theme.Button("Sfoglia...", 90, 28);
		browse.Location = new Point(440, 8);
		browse.Click += (_, __) =>
		{
			using FolderBrowserDialog d = new FolderBrowserDialog { Description = "Cartella di quarantena PCXX1 (anche su USB)" };
			if (d.ShowDialog(this) == DialogResult.OK)
			{
				_root.Text = d.SelectedPath;
				Reload();
			}
		};
		Button reload = Theme.Button("Aggiorna", 90, 28);
		reload.Location = new Point(540, 8);
		reload.Click += (_, __) => Reload();
		top.Controls.AddRange(new Control[] { _root, browse, reload });

		_items.Columns.Add("Originale", 420);
		_items.Columns.Add("Dimensione", 100);
		_items.Columns.Add("SHA-256", 280);
		_items.Columns.Add("Quando", 140);

		FlowLayoutPanel bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(10, 8, 10, 0) };
		Button one = Theme.Button("Ripristina selezionato", 170, 30);
		one.Click += (_, __) => Restore(false);
		Button all = Theme.Button("Ripristina sessione", 160, 30);
		all.Click += (_, __) => Restore(true);
		bottom.Controls.Add(one);
		bottom.Controls.Add(all);

		_sessions.SelectedIndexChanged += (_, __) => ShowSession();
		Controls.Add(_items);
		Controls.Add(_sessions);
		Controls.Add(bottom);
		Controls.Add(top);
		_prog.Dock = DockStyle.Bottom;
		Controls.Add(_prog);
		Shown += (_, __) => Reload();
	}

	private void Reload()
	{
		_sessions.Items.Clear();
		foreach (QuarantineManifest man in QuarantineStore.ListSessions(_root.Text.Trim()))
		{
			_sessions.Items.Add(man);
		}
		_sessions.DisplayMember = "Session";
		if (_sessions.Items.Count > 0)
		{
			_sessions.SelectedIndex = 0;
		}
	}

	private void ShowSession()
	{
		_items.Items.Clear();
		_current = _sessions.SelectedItem as QuarantineManifest;
		if (_current == null)
		{
			return;
		}
		foreach (QuarantineItem it in _current.Items)
		{
			ListViewItem row = new ListViewItem(it.OriginalPath);
			row.SubItems.Add(it.Size.ToString("N0"));
			row.SubItems.Add(it.Sha256);
			row.SubItems.Add(it.Timestamp);
			row.Tag = it;
			_items.Items.Add(row);
		}
	}

	private void Restore(bool whole)
	{
		if (_current == null)
		{
			return;
		}
		_prog.Begin(whole ? "Ripristino sessione" : "Ripristino elemento");
		try
		{
			if (whole)
			{
				int n = QuarantineStore.RestoreSession(_current, verifyHash: true, (i, tot) => _prog.Report(tot == 0 ? 100 : i * 100 / tot));
				MessageBox.Show(this, "Ripristinati " + n + " elementi con verifica di integrità.", Text);
			}
			else if (_items.SelectedItems.Count == 1 && _items.SelectedItems[0].Tag is QuarantineItem it)
			{
				QuarantineStore.RestoreItem(it, verifyHash: true);
				_prog.Report(100);
			}
			_prog.Finish(ProgressOutcome.Completed);
			Reload();
		}
		catch (Exception ex)
		{
			_prog.Finish(ProgressOutcome.Error, ex.Message);
			MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}
