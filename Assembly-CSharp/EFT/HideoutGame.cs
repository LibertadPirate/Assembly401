using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;
using JsonType;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001285 RID: 4741
	public class HideoutGame : BaseLocalGame<HideoutPlayerOwner>
	{
		// Token: 0x060096EF RID: 38639 RVA: 0x004C1120 File Offset: 0x004BF320
		public static HideoutGame smethod_6(IInputTree inputTree, GameWorld gameWorld, Profile profile, GClass3388 originalInventory, GameDateTime backendDateTime, InsuranceCompanyClass insurance, GameUI gameUI, LocationSettingsClass.Location location, TimeAndWeatherSettings timeAndWeather, WavesSettings wavesSettings, EDateTime dateTime, Callback<ExitStatus, TimeSpan, MetricsClass> callback, float fixedDeltaTime, EUpdateQueue updateQueue, ISession backEndSession, HealthControllerClass healthController)
		{
			HideoutGame hideoutGame = BaseLocalGame<HideoutPlayerOwner>.smethod_0<HideoutGame>(inputTree, profile, gameWorld, backendDateTime, insurance, gameUI, location, timeAndWeather, wavesSettings, dateTime, callback, fixedDeltaTime, updateQueue, backEndSession, null, null, null, null);
			hideoutGame.healthControllerClass = healthController;
			hideoutGame.gclass3388_0 = originalInventory;
			LocalQuestControllerClass localQuestControllerClass = new LocalQuestControllerClass(profile, originalInventory, backEndSession);
			hideoutGame.localQuestControllerClass = localQuestControllerClass;
			hideoutGame.localQuestControllerClass.Init();
			hideoutGame.localQuestControllerClass.Run();
			LocalPlayerAchievementControllerClass localPlayerAchievementControllerClass = new LocalPlayerAchievementControllerClass(profile, originalInventory, localQuestControllerClass.Quests, backEndSession, true);
			hideoutGame.localPlayerAchievementControllerClass = localPlayerAchievementControllerClass;
			hideoutGame.localPlayerAchievementControllerClass.Init();
			hideoutGame.localPlayerAchievementControllerClass.Run();
			GClass3619 gclass = new GClass3619(profile, localQuestControllerClass, originalInventory);
			hideoutGame.gclass3619_0 = gclass;
			return hideoutGame;
		}

		// Token: 0x060096F0 RID: 38640 RVA: 0x004C11CC File Offset: 0x004BF3CC
		public override Task<LocalPlayer> vmethod_3(GameWorld gameWorld, int playerId, Vector3 position, Quaternion rotation, string layerName, string prefix, EPointOfView pointOfView, Profile profile, bool aiControl, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, Func<float> getSensitivity, Func<float> getAimingSensitivity, IStatisticsManager statisticsManager, ISession session, ELocalMode localMode)
		{
			HideoutGame.Struct536 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalPlayer>.Create();
			@struct.hideoutGame_0 = this;
			@struct.gameWorld = gameWorld;
			@struct.playerId = playerId;
			@struct.position = position;
			@struct.rotation = rotation;
			@struct.profile = profile;
			@struct.armsUpdateMode = armsUpdateMode;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutGame.Struct536>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096F1 RID: 38641 RVA: 0x001DC3D0 File Offset: 0x001DA5D0
		public override IEnumerator vmethod_2()
		{
			HideoutGame.Class1641 @class = new HideoutGame.Class1641(0);
			@class.hideoutGame_0 = this;
			return @class;
		}

		// Token: 0x060096F2 RID: 38642 RVA: 0x004C1244 File Offset: 0x004BF444
		public override void vmethod_6()
		{
			base.GameTimer.Start(null, null);
			this.Spawn();
			this.dateTime_0 = EFTDateTimeClass.Now;
			base.Status = GameStatus.Started;
			ConsoleScreen.ApplyStartCommands();
		}

		// Token: 0x060096F3 RID: 38643 RVA: 0x001DC3DF File Offset: 0x001DA5DF
		public override void vmethod_4()
		{
			this.Stop(base.Profile_0.Id, ExitStatus.Left, null, 0f);
		}

		// Token: 0x060096F4 RID: 38644 RVA: 0x001DC3F9 File Offset: 0x001DA5F9
		public void method_21()
		{
			base.PlayerOwner.Player.OnGameSessionEnd(ExitStatus.Left, base.PastTime, base.Location_0.Id, string.Empty);
		}

		// Token: 0x060096F5 RID: 38645 RVA: 0x001DC422 File Offset: 0x001DA622
		public override void Dispose()
		{
			base.Dispose();
			this.method_21();
			this.CleanUp();
		}

		// Token: 0x04007C54 RID: 31828
		private GClass3388 gclass3388_0;

		// Token: 0x04007C55 RID: 31829
		private HealthControllerClass healthControllerClass;

		// Token: 0x04007C56 RID: 31830
		private LocalQuestControllerClass localQuestControllerClass;

		// Token: 0x04007C57 RID: 31831
		private LocalPlayerAchievementControllerClass localPlayerAchievementControllerClass;

		// Token: 0x04007C58 RID: 31832
		private GClass3619 gclass3619_0;

		// Token: 0x02002BE1 RID: 11233
		[CompilerGenerated]
		[Serializable]
		public class Class1640
		{
			// Token: 0x06012ED0 RID: 77520 RVA: 0x00245B0D File Offset: 0x00243D0D
			public float method_0()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseSensitivity;
			}

			// Token: 0x06012ED1 RID: 77521 RVA: 0x00245B28 File Offset: 0x00243D28
			public float method_1()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseAimingSensitivity;
			}

			// Token: 0x0400F7CF RID: 63439
			public static readonly HideoutGame.Class1640 class1640_0 = new HideoutGame.Class1640();

			// Token: 0x0400F7D0 RID: 63440
			public static Func<float> func_0;

			// Token: 0x0400F7D1 RID: 63441
			public static Func<float> func_1;
		}
	}
}
