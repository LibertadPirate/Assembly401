using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.UI;
using EFT.UI.Screens;
using UnityEngine;

// Token: 0x020014A5 RID: 5285
public abstract class GClass2475
{
	// Token: 0x17001956 RID: 6486
	// (get) Token: 0x0600A99B RID: 43419 RVA: 0x001E8EF6 File Offset: 0x001E70F6
	public static Player Player
	{
		get
		{
			return GClass870.FindUnityObjectOfType<Player>();
		}
	}

	// Token: 0x0600A99C RID: 43420 RVA: 0x001E8EFD File Offset: 0x001E70FD
	public static void UnloadUnusedResources()
	{
		GClass14.PrintMemoryUsage();
		Resources.UnloadUnusedAssets().completed += GClass2475.Class2040.class2040_0.method_0;
	}

	// Token: 0x0600A99D RID: 43421 RVA: 0x004FBCC8 File Offset: 0x004F9EC8
	public static void DeleteAll<T>() where T : Component
	{
		T[] array = GClass870.FindUnityObjectsOfType<T>();
		for (int i = 0; i < array.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(array[i]);
		}
	}

	// Token: 0x0600A99E RID: 43422 RVA: 0x001E8F2D File Offset: 0x001E712D
	public static Task WaitScreenChanged(EEftScreenType eftScreenType)
	{
		GClass2475.Class2041 @class = new GClass2475.Class2041();
		@class.eftScreenType = eftScreenType;
		return GClass2475.WaitScreenChanged(new Predicate<EEftScreenType>(@class.method_0));
	}

	// Token: 0x0600A99F RID: 43423 RVA: 0x001E8F4B File Offset: 0x001E714B
	public static Task WaitScreenChangedToAnother(EEftScreenType eftScreenType)
	{
		GClass2475.Class2042 @class = new GClass2475.Class2042();
		@class.eftScreenType = eftScreenType;
		return GClass2475.WaitScreenChanged(new Predicate<EEftScreenType>(@class.method_0));
	}

	// Token: 0x0600A9A0 RID: 43424 RVA: 0x004FBCFC File Offset: 0x004F9EFC
	public static Task WaitScreenChanged(Predicate<EEftScreenType> isNeededScreenType)
	{
		GClass2475.Struct766 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.isNeededScreenType = isNeededScreenType;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2475.Struct766>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A9A1 RID: 43425 RVA: 0x004FBD40 File Offset: 0x004F9F40
	public static T GetUIScreen<T>(EEftScreenType eftScreenType) where T : UIScreen
	{
		object[] array = new object[2];
		array[0] = eftScreenType;
		object[] array2 = array;
		GClass2475.MethodInfo_0.Invoke(CurrentScreenSingletonClass.Instance, array2);
		return (T)((object)array2[1]);
	}

	// Token: 0x0600A9A2 RID: 43426 RVA: 0x004FBD78 File Offset: 0x004F9F78
	public static Task WaitGameStarted()
	{
		GClass2475.Struct765 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2475.Struct765>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040088D5 RID: 35029
	[NonSerialized]
	public static MethodInfo MethodInfo_0 = typeof(UserInterfaceClass<EEftScreenType>).GetMethod("TryGetScreen", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x02002E88 RID: 11912
	[CompilerGenerated]
	[Serializable]
	public class Class2040
	{
		// Token: 0x06013683 RID: 79491 RVA: 0x0024AB79 File Offset: 0x00248D79
		public void method_0(AsyncOperation _)
		{
			MemoryControllerClass.Collect(true);
			ConsoleScreen.Log("resources unloaded");
			GClass14.PrintMemoryUsage();
		}

		// Token: 0x04010225 RID: 66085
		public static readonly GClass2475.Class2040 class2040_0 = new GClass2475.Class2040();

		// Token: 0x04010226 RID: 66086
		public static Action<AsyncOperation> action_0;
	}

	// Token: 0x02002E89 RID: 11913
	[CompilerGenerated]
	public class Class2041
	{
		// Token: 0x06013685 RID: 79493 RVA: 0x0024AB99 File Offset: 0x00248D99
		public bool method_0(EEftScreenType st)
		{
			return st == this.eftScreenType;
		}

		// Token: 0x04010227 RID: 66087
		public EEftScreenType eftScreenType;
	}

	// Token: 0x02002E8A RID: 11914
	[CompilerGenerated]
	public class Class2042
	{
		// Token: 0x06013687 RID: 79495 RVA: 0x0024ABAC File Offset: 0x00248DAC
		public bool method_0(EEftScreenType st)
		{
			return st != this.eftScreenType;
		}

		// Token: 0x04010228 RID: 66088
		public EEftScreenType eftScreenType;
	}

	// Token: 0x02002E8B RID: 11915
	[CompilerGenerated]
	public class Class2043
	{
		// Token: 0x06013689 RID: 79497 RVA: 0x0024ABC2 File Offset: 0x00248DC2
		public void method_0(EEftScreenType currentScreen)
		{
			if (!this.isNeededScreenType(currentScreen))
			{
				return;
			}
			CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.method_0;
			this.waiting.SetResult(true);
		}

		// Token: 0x04010229 RID: 66089
		public Predicate<EEftScreenType> isNeededScreenType;

		// Token: 0x0401022A RID: 66090
		public TaskCompletionSource<bool> waiting;
	}

	// Token: 0x02002E8C RID: 11916
	[CompilerGenerated]
	public class Class2044
	{
		// Token: 0x0601368B RID: 79499 RVA: 0x0024ABFD File Offset: 0x00248DFD
		public void method_0()
		{
			this.gameWorld.AfterGameStarted -= this.method_0;
			this.waitGameStartedEvent.SetResult(true);
		}

		// Token: 0x0401022B RID: 66091
		public GameWorld gameWorld;

		// Token: 0x0401022C RID: 66092
		public TaskCompletionSource<bool> waitGameStartedEvent;
	}
}
