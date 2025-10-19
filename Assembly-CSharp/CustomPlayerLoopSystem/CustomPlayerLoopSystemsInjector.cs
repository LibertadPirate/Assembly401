using System;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000CFE RID: 3326
	public abstract class CustomPlayerLoopSystemsInjector
	{
		// Token: 0x06006752 RID: 26450 RVA: 0x00427048 File Offset: 0x00425248
		[RuntimeInitializeOnLoadMethod]
		public static void Injection()
		{
			Application.quitting += CustomPlayerLoopSystemsInjector.OnQuit;
			GClass660.InsertAsSubSystem(typeof(EarlyUpdate), StartOfFrame.GetNewSystem(), GClass660.EOrderType.First);
			GClass660.InsertAsSubSystem(typeof(PostLateUpdate), EndOfFrame.GetNewSystem(), GClass660.EOrderType.Last);
			GClass660.InsertAsSubSystem(typeof(EarlyUpdate), FrameCounter.GetNewSystem(), GClass660.EOrderType.First);
			CustomPlayerLoopSystemsInjector.MoveUNetUpdateSystemOnPreUpdate();
			CustomPlayerLoopSystemsInjector.InjectPostUNetUpdateSystem();
			CustomPlayerLoopSystemsInjector.InjectDataProviderSyncUpdate();
			CustomPlayerLoopSystemsInjector.InjectGlobalEventsOnPreUpdate();
			GClass660.InsertAsSubSystem(typeof(FixedUpdate), StartOfFixedUpdate.GetNewSystem(), GClass660.EOrderType.First);
			GClass660.InsertAsSubSystem(typeof(FixedUpdate), EndOfFixedUpdate.GetNewSystem(), GClass660.EOrderType.Last);
			GClass660.InsertAsSubSystem(typeof(Update), StartOfUpdate.GetNewSystem(), GClass660.EOrderType.First);
			GClass660.InsertAsSubSystem(typeof(Update), EndOfUpdate.GetNewSystem(), GClass660.EOrderType.Last);
			GClass660.InsertAsSubSystem(typeof(PostLateUpdate), StartOfPostLateUpdate.GetNewSystem(), GClass660.EOrderType.First);
			GClass660.PrintAllPlayerLoopSystems();
		}

		// Token: 0x06006753 RID: 26451 RVA: 0x001BD152 File Offset: 0x001BB352
		public static void MoveUNetUpdateSystemOnPreUpdate()
		{
			GClass660.InsertAsSubSystem(typeof(PreUpdate), UNetUpdate.GetNewSystem(), GClass660.EOrderType.Last);
		}

		// Token: 0x06006754 RID: 26452 RVA: 0x001BD169 File Offset: 0x001BB369
		public static void InjectGlobalEventsOnPreUpdate()
		{
			GClass660.InsertAsSubSystem(typeof(PreUpdate), GlobalEventsClear.GetNewSystem(), GClass660.EOrderType.Last);
			GClass660.InsertAsSubSystem(typeof(PreUpdate), GlobalEventsApply.GetNewSystem(), GClass660.EOrderType.Last);
		}

		// Token: 0x06006755 RID: 26453 RVA: 0x001BD195 File Offset: 0x001BB395
		public static void InjectDataProviderSyncUpdate()
		{
			GClass660.InsertAsSubSystem(typeof(PreUpdate), DataProviderSyncUpdate.GetNewSystem(), GClass660.EOrderType.Last);
		}

		// Token: 0x06006756 RID: 26454 RVA: 0x001BD1AC File Offset: 0x001BB3AC
		public static void MoveUNetUpdateSystemOnFixedUpdate()
		{
			GClass660.InsertAsSubSystem(typeof(FixedUpdate), UNetUpdate.GetNewSystem(), GClass660.EOrderType.First);
		}

		// Token: 0x06006757 RID: 26455 RVA: 0x001BD1C3 File Offset: 0x001BB3C3
		public static void InjectPostUNetUpdateSystem()
		{
			GClass660.InsertAsSiblingSystem(typeof(UNetUpdate), PostUNetUpdate.GetNewSystem(), GClass660.EOrderType.Last);
		}

		// Token: 0x06006758 RID: 26456 RVA: 0x001BD1DA File Offset: 0x001BB3DA
		public static void OnQuit()
		{
			GClass660.ResetGameLoop();
		}
	}
}
