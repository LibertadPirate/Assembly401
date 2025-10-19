using System;
using System.Threading.Tasks;
using EFT.Console.Core;
using EFT.UI.Screens;

// Token: 0x020014A7 RID: 5287
[ConsoleCommand("ui.waitscreen", "", null, "", new string[]
{

})]
public class GClass2477 : AsyncCommand
{
	// Token: 0x17001958 RID: 6488
	// (get) Token: 0x0600A9A7 RID: 43431 RVA: 0x001E8FAB File Offset: 0x001E71AB
	public override object[] ArgumentsValue
	{
		get
		{
			return new object[]
			{
				this.EeftScreenType_0
			};
		}
	}

	// Token: 0x0600A9A8 RID: 43432 RVA: 0x001E8FC1 File Offset: 0x001E71C1
	public GClass2477(EEftScreenType eftScreenType)
	{
		this.EeftScreenType_0 = eftScreenType;
	}

	// Token: 0x0600A9A9 RID: 43433 RVA: 0x001E8FD0 File Offset: 0x001E71D0
	public override Task Execute()
	{
		return GClass2475.WaitScreenChanged(this.EeftScreenType_0);
	}

	// Token: 0x040088D7 RID: 35031
	[NonSerialized]
	public EEftScreenType EeftScreenType_0;
}
