using System.Drawing;
using System.Windows.Forms;

namespace ISinapsiPCXX1;

internal sealed class DarkMenuColors : ProfessionalColorTable
{
	public override Color ToolStripDropDownBackground => Theme.BgPanel;

	public override Color MenuBorder => Theme.Accent;

	public override Color MenuItemBorder => Theme.Accent;

	public override Color MenuItemSelected => Theme.BgApp;

	public override Color MenuItemSelectedGradientBegin => Theme.BgApp;

	public override Color MenuItemSelectedGradientEnd => Theme.BgApp;

	public override Color SeparatorDark => Theme.TextDim;

	public override Color SeparatorLight => Theme.BgPanel;

	public override Color ImageMarginGradientBegin => Theme.BgPanel;

	public override Color ImageMarginGradientMiddle => Theme.BgPanel;

	public override Color ImageMarginGradientEnd => Theme.BgPanel;
}
