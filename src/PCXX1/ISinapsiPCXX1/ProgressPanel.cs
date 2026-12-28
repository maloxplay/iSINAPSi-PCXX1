using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class ProgressPanel : Panel
{
	public readonly NeonProgress Bar;

	public readonly Label Step;

	public readonly Label Time;

	public readonly ProgressTracker Tracker = new ProgressTracker();

	private readonly Timer _tick = new Timer
	{
		Interval = 100
	};

	public ProgressPanel()
		: this(new NeonProgress(), new Label(), new Label())
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	//IL_0015: Expected O, but got Unknown
	//IL_0015: Expected O, but got Unknown


	public ProgressPanel(NeonProgress bar, Label step, Label time)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		Bar = bar;
		Step = step;
		Time = time;
		((Control)this).BackColor = Theme.BgPanel;
		((Control)this).Padding = new Padding(10, 6, 10, 8);
		((Control)this).Height = 58;
		((Control)Step).AutoSize = false;
		((Control)Step).Dock = (DockStyle)5;
		((Control)Step).ForeColor = Theme.TextDim;
		Step.TextAlign = (ContentAlignment)1;
		Step.AutoEllipsis = true;
		if (string.IsNullOrEmpty(((Control)Step).Text))
		{
			((Control)Step).Text = "Nessuna operazione in corso.";
		}
		((Control)Time).AutoSize = false;
		((Control)Time).Dock = (DockStyle)4;
		((Control)Time).Width = 240;
		Time.TextAlign = (ContentAlignment)4;
		((Control)Time).ForeColor = Theme.TextDim;
		Panel val = new Panel
		{
			Dock = (DockStyle)2,
			Height = 22,
			BackColor = Theme.BgPanel
		};
		((Control)Bar).Dock = (DockStyle)5;
		Bar.Minimum = 0;
		Bar.Maximum = 100;
		((Control)val).Controls.Add((Control)(object)Bar);
		((Control)this).Controls.Add((Control)(object)Step);
		((Control)this).Controls.Add((Control)(object)Time);
		((Control)this).Controls.Add((Control)(object)val);
		_tick.Tick += delegate
		{
			if (Tracker.Running)
			{
				((Control)Time).Text = "Tempo trascorso " + Tracker.TimeText;
			}
		};
		((Component)this).Disposed += delegate
		{
			((Component)(object)_tick).Dispose();
		};
	}

	public void Begin(string text)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				Begin(text2);
			});
			return;
		}
		Tracker.Start();
		Bar.Indeterminate = false;
		Bar.Value = 0;
		((Control)Step).Text = text2;
		((Control)Step).ForeColor = Theme.Text;
		((Control)Time).ForeColor = Theme.TextDim;
		((Control)Time).Text = "Tempo trascorso 00:00";
		_tick.Start();
	}

	public void Report(int pct, string? text = null)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				Report(pct, text2);
			});
			return;
		}
		Bar.Value = Tracker.Report(pct);
		Bar.Indeterminate = Tracker.Indeterminate;
		if (!string.IsNullOrEmpty(text2))
		{
			((Control)Step).Text = text2;
		}
	}

	public void Finish(ProgressOutcome o, string? text = null)
	{
		string text2 = text;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).BeginInvoke((Delegate)(Action)delegate
			{
				Finish(o, text2);
			});
			return;
		}
		_tick.Stop();
		string text3 = Tracker.Finish(o);
		Bar.Indeterminate = false;
		Bar.Value = Tracker.Percent;
		((Control)Time).Text = text3;
		((Control)Time).ForeColor = ((o == ProgressOutcome.Completed) ? Theme.Ok : ((o == ProgressOutcome.Cancelled) ? Theme.Warn : Theme.Err));
		if (text2 != null)
		{
			((Control)Step).Text = text2;
			((Control)Step).ForeColor = ((Control)Time).ForeColor;
		}
	}
}
