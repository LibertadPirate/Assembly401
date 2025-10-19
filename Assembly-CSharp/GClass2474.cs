using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Console.Core;
using EFT.UI;
using UnityEngine;

// Token: 0x020014A4 RID: 5284
public class GClass2474
{
	// Token: 0x0600A996 RID: 43414 RVA: 0x001E8EDF File Offset: 0x001E70DF
	[ConsoleCommand("quit", "", null, "", new string[]
	{
		"q"
	})]
	public static void Quit()
	{
		Application.Quit();
	}

	// Token: 0x0600A997 RID: 43415 RVA: 0x001E8EE6 File Offset: 0x001E70E6
	[ConsoleCommand("quit_with_code", "", null, "", new string[]
	{

	})]
	public static void QuitWithCode(int code)
	{
		Application.Quit(code);
	}

	// Token: 0x0600A998 RID: 43416 RVA: 0x004FBC3C File Offset: 0x004F9E3C
	[ConsoleCommand("fps", "", null, "", new string[]
	{

	})]
	public static void Fps([ConsoleArgument("0", "0..3 - view format")] int mode)
	{
		TMP_FPSCounter fpscounter = MonoBehaviourSingleton<PreloaderUI>.Instance.FPSCounter;
		if (mode > 0)
		{
			fpscounter.Show(mode);
			ClientPlayer.RTTEnabled = true;
			return;
		}
		fpscounter.Hide();
		ClientPlayer.RTTEnabled = false;
	}

	// Token: 0x0600A999 RID: 43417 RVA: 0x004FBC74 File Offset: 0x004F9E74
	[ConsoleCommand("perftest", "perftest", "", "", new string[]
	{

	})]
	public static Task PerfTest(int overall, int every, string label)
	{
		GClass2474.Struct764 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.overall = overall;
		@struct.every = every;
		@struct.label = label;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2474.Struct764>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x02002E86 RID: 11910
	[CompilerGenerated]
	public class Class2039
	{
		// Token: 0x0601367E RID: 79486 RVA: 0x0024AB49 File Offset: 0x00248D49
		public void method_0()
		{
			this.executeComplete.SetResult(true);
		}

		// Token: 0x0401021E RID: 66078
		public TaskCompletionSource<bool> executeComplete;
	}
}
