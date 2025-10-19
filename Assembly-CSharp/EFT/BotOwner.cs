using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.Animations;
using EFT.CameraControl;
using EFT.Game.Spawning;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

namespace EFT
{
	// Token: 0x0200109A RID: 4250
	public class BotOwner : MonoBehaviour, IPlayer
	{
		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060084B6 RID: 33974 RVA: 0x001D06AE File Offset: 0x001CE8AE
		public bool KeepZoneOnSpawn
		{
			get
			{
				return this.SpawnProfileData.KeepZoneOnSpawn;
			}
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060084B7 RID: 33975 RVA: 0x001D06BB File Offset: 0x001CE8BB
		// (set) Token: 0x060084B8 RID: 33976 RVA: 0x001D06C3 File Offset: 0x001CE8C3
		public StandartBotBrain Brain { get; set; }

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060084B9 RID: 33977 RVA: 0x001D06CC File Offset: 0x001CE8CC
		// (set) Token: 0x060084BA RID: 33978 RVA: 0x001D06D4 File Offset: 0x001CE8D4
		public float ENEMY_LOOK_AT_ME { get; set; }

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x060084BB RID: 33979 RVA: 0x001D06DD File Offset: 0x001CE8DD
		public float ActivateTime
		{
			get
			{
				return this._activateTime;
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x060084BC RID: 33980 RVA: 0x001D06E5 File Offset: 0x001CE8E5
		// (set) Token: 0x060084BD RID: 33981 RVA: 0x001D06ED File Offset: 0x001CE8ED
		public LookSensor LookSensor { get; set; }

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x060084BE RID: 33982 RVA: 0x001D06F6 File Offset: 0x001CE8F6
		// (set) Token: 0x060084BF RID: 33983 RVA: 0x001D06FE File Offset: 0x001CE8FE
		public DeadBodyData DeadBodyData { get; set; }

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x060084C0 RID: 33984 RVA: 0x001D0707 File Offset: 0x001CE907
		// (set) Token: 0x060084C1 RID: 33985 RVA: 0x001D070F File Offset: 0x001CE90F
		public BotLay BotLay { get; set; }

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x060084C2 RID: 33986 RVA: 0x001D0718 File Offset: 0x001CE918
		// (set) Token: 0x060084C3 RID: 33987 RVA: 0x001D0720 File Offset: 0x001CE920
		public BotTilt Tilt { get; set; }

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x060084C4 RID: 33988 RVA: 0x001D0729 File Offset: 0x001CE929
		// (set) Token: 0x060084C5 RID: 33989 RVA: 0x001D0731 File Offset: 0x001CE931
		public BotExfiltrationData Exfiltration { get; set; }

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x060084C6 RID: 33990 RVA: 0x001D073A File Offset: 0x001CE93A
		// (set) Token: 0x060084C7 RID: 33991 RVA: 0x001D0742 File Offset: 0x001CE942
		public BotCalcGoal GoalCulculator { get; set; }

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x060084C8 RID: 33992 RVA: 0x001D074B File Offset: 0x001CE94B
		// (set) Token: 0x060084C9 RID: 33993 RVA: 0x001D0753 File Offset: 0x001CE953
		public BotGoToPointData GoToSomePointData { get; set; }

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x060084CA RID: 33994 RVA: 0x001D075C File Offset: 0x001CE95C
		// (set) Token: 0x060084CB RID: 33995 RVA: 0x001D0764 File Offset: 0x001CE964
		public LookData LookData { get; set; }

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x060084CC RID: 33996 RVA: 0x001D076D File Offset: 0x001CE96D
		// (set) Token: 0x060084CD RID: 33997 RVA: 0x001D0775 File Offset: 0x001CE975
		public BotLight BotLight { get; set; }

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x060084CE RID: 33998 RVA: 0x001D077E File Offset: 0x001CE97E
		// (set) Token: 0x060084CF RID: 33999 RVA: 0x001D0786 File Offset: 0x001CE986
		public BotTurnAwayLight BotTurnAwayLight { get; set; }

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x060084D0 RID: 34000 RVA: 0x001D078F File Offset: 0x001CE98F
		// (set) Token: 0x060084D1 RID: 34001 RVA: 0x001D0797 File Offset: 0x001CE997
		public BotCoverSearchInfo CoverSearchInfo { get; set; }

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x060084D2 RID: 34002 RVA: 0x001D07A0 File Offset: 0x001CE9A0
		// (set) Token: 0x060084D3 RID: 34003 RVA: 0x001D07A8 File Offset: 0x001CE9A8
		public BotBoss Boss { get; set; }

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x060084D4 RID: 34004 RVA: 0x001D07B1 File Offset: 0x001CE9B1
		// (set) Token: 0x060084D5 RID: 34005 RVA: 0x001D07B9 File Offset: 0x001CE9B9
		public BotLeaveData LeaveData { get; set; }

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x060084D6 RID: 34006 RVA: 0x001D07C2 File Offset: 0x001CE9C2
		// (set) Token: 0x060084D7 RID: 34007 RVA: 0x001D07CA File Offset: 0x001CE9CA
		public BotFollower BotFollower { get; set; }

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x060084D8 RID: 34008 RVA: 0x001D07D3 File Offset: 0x001CE9D3
		// (set) Token: 0x060084D9 RID: 34009 RVA: 0x001D07DB File Offset: 0x001CE9DB
		public BotNeutralsCheskData NeutralsCheskData { get; set; }

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x060084DA RID: 34010 RVA: 0x001D07E4 File Offset: 0x001CE9E4
		// (set) Token: 0x060084DB RID: 34011 RVA: 0x001D07EC File Offset: 0x001CE9EC
		public BotNightVisionData NightVision { get; set; }

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x060084DC RID: 34012 RVA: 0x001D07F5 File Offset: 0x001CE9F5
		// (set) Token: 0x060084DD RID: 34013 RVA: 0x001D07FD File Offset: 0x001CE9FD
		public BotLoyaltyData LoyaltyData { get; set; }

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x060084DE RID: 34014 RVA: 0x001D0806 File Offset: 0x001CEA06
		// (set) Token: 0x060084DF RID: 34015 RVA: 0x001D080E File Offset: 0x001CEA0E
		public BotMinesData MinesData { get; set; }

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x060084E0 RID: 34016 RVA: 0x001D0817 File Offset: 0x001CEA17
		// (set) Token: 0x060084E1 RID: 34017 RVA: 0x001D081F File Offset: 0x001CEA1F
		public BotMinesRealtimePlaceFinder MinesRealtimePlaceFinder { get; set; }

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x060084E2 RID: 34018 RVA: 0x001D0828 File Offset: 0x001CEA28
		// (set) Token: 0x060084E3 RID: 34019 RVA: 0x001D0830 File Offset: 0x001CEA30
		public BotVoxelesPersonalData VoxelesPersonalData { get; set; }

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x060084E4 RID: 34020 RVA: 0x001D0839 File Offset: 0x001CEA39
		// (set) Token: 0x060084E5 RID: 34021 RVA: 0x001D0841 File Offset: 0x001CEA41
		public BotAssaultBuildingData AssaultBuildingData { get; set; }

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x060084E6 RID: 34022 RVA: 0x001D084A File Offset: 0x001CEA4A
		// (set) Token: 0x060084E7 RID: 34023 RVA: 0x001D0852 File Offset: 0x001CEA52
		public BotRun BotRun { get; set; }

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x060084E8 RID: 34024 RVA: 0x001D085B File Offset: 0x001CEA5B
		// (set) Token: 0x060084E9 RID: 34025 RVA: 0x001D0863 File Offset: 0x001CEA63
		public BotSteering Steering { get; set; }

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x060084EA RID: 34026 RVA: 0x001D086C File Offset: 0x001CEA6C
		// (set) Token: 0x060084EB RID: 34027 RVA: 0x001D0874 File Offset: 0x001CEA74
		public BotEnemyLookData EnemyLookData { get; set; }

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x060084EC RID: 34028 RVA: 0x001D087D File Offset: 0x001CEA7D
		// (set) Token: 0x060084ED RID: 34029 RVA: 0x001D0885 File Offset: 0x001CEA85
		public BotGrenadeToPortal GrenadeToPortal { get; set; }

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x060084EE RID: 34030 RVA: 0x001D088E File Offset: 0x001CEA8E
		// (set) Token: 0x060084EF RID: 34031 RVA: 0x001D0896 File Offset: 0x001CEA96
		public FindPlaceToShootManager FindPlaceToShoot { get; set; }

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x060084F0 RID: 34032 RVA: 0x001D089F File Offset: 0x001CEA9F
		// (set) Token: 0x060084F1 RID: 34033 RVA: 0x001D08A7 File Offset: 0x001CEAA7
		public BotHealAnotherTarget HealAnotherTarget { get; set; }

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x060084F2 RID: 34034 RVA: 0x001D08B0 File Offset: 0x001CEAB0
		// (set) Token: 0x060084F3 RID: 34035 RVA: 0x001D08B8 File Offset: 0x001CEAB8
		public BotNearDoorData NearDoorData { get; set; }

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x060084F4 RID: 34036 RVA: 0x001D08C1 File Offset: 0x001CEAC1
		// (set) Token: 0x060084F5 RID: 34037 RVA: 0x001D08C9 File Offset: 0x001CEAC9
		public BotRandomPlanItemDropper RandomPlanItemDropper { get; set; }

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x060084F6 RID: 34038 RVA: 0x001D08D2 File Offset: 0x001CEAD2
		// (set) Token: 0x060084F7 RID: 34039 RVA: 0x001D08DA File Offset: 0x001CEADA
		public BotPeaceHardAim PeaceHardAim { get; set; }

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x060084F8 RID: 34040 RVA: 0x001D08E3 File Offset: 0x001CEAE3
		// (set) Token: 0x060084F9 RID: 34041 RVA: 0x001D08EB File Offset: 0x001CEAEB
		public BotPeaceLook PeaceLook { get; set; }

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x060084FA RID: 34042 RVA: 0x001D08F4 File Offset: 0x001CEAF4
		// (set) Token: 0x060084FB RID: 34043 RVA: 0x001D08FC File Offset: 0x001CEAFC
		public BotUnityEditorRunChecker UnityEditorRunChecker { get; set; }

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x060084FC RID: 34044 RVA: 0x001D0905 File Offset: 0x001CEB05
		// (set) Token: 0x060084FD RID: 34045 RVA: 0x001D090D File Offset: 0x001CEB0D
		public BotDogFight DogFight { get; set; }

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x060084FE RID: 34046 RVA: 0x001D0916 File Offset: 0x001CEB16
		// (set) Token: 0x060084FF RID: 34047 RVA: 0x001D091E File Offset: 0x001CEB1E
		public BotPriorityAxeTarget PriorityAxeTarget { get; set; }

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06008500 RID: 34048 RVA: 0x001D0927 File Offset: 0x001CEB27
		// (set) Token: 0x06008501 RID: 34049 RVA: 0x001D092F File Offset: 0x001CEB2F
		public BotFriendChecker FriendChecker { get; set; }

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06008502 RID: 34050 RVA: 0x001D0938 File Offset: 0x001CEB38
		// (set) Token: 0x06008503 RID: 34051 RVA: 0x001D0940 File Offset: 0x001CEB40
		public BotNavMeshCutterController NavMeshCutterController { get; set; }

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06008504 RID: 34052 RVA: 0x001D0949 File Offset: 0x001CEB49
		// (set) Token: 0x06008505 RID: 34053 RVA: 0x001D0951 File Offset: 0x001CEB51
		public BotAvoidDangerPlaces BotAvoidDangerPlaces { get; set; }

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06008506 RID: 34054 RVA: 0x001D095A File Offset: 0x001CEB5A
		// (set) Token: 0x06008507 RID: 34055 RVA: 0x001D0962 File Offset: 0x001CEB62
		public BotBewarePlantedMine BewarePlantedMine { get; set; }

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06008508 RID: 34056 RVA: 0x001D096B File Offset: 0x001CEB6B
		// (set) Token: 0x06008509 RID: 34057 RVA: 0x001D0973 File Offset: 0x001CEB73
		public BotBewareGrenade BewareGrenade { get; set; }

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x0600850A RID: 34058 RVA: 0x001D097C File Offset: 0x001CEB7C
		// (set) Token: 0x0600850B RID: 34059 RVA: 0x001D0984 File Offset: 0x001CEB84
		public BotBewareBTR BewareBTR { get; set; }

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x0600850C RID: 34060 RVA: 0x001D098D File Offset: 0x001CEB8D
		// (set) Token: 0x0600850D RID: 34061 RVA: 0x001D0995 File Offset: 0x001CEB95
		public BotPlayerFollowData PlayerFollowData { get; set; }

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x0600850E RID: 34062 RVA: 0x001D099E File Offset: 0x001CEB9E
		// (set) Token: 0x0600850F RID: 34063 RVA: 0x001D09A6 File Offset: 0x001CEBA6
		public BotMoveToEnemyData MoveToEnemyData { get; set; }

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x06008510 RID: 34064 RVA: 0x001D09AF File Offset: 0x001CEBAF
		// (set) Token: 0x06008511 RID: 34065 RVA: 0x001D09B7 File Offset: 0x001CEBB7
		public ArtilleryDangerPlace ArtilleryDangerPlace { get; set; }

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x06008512 RID: 34066 RVA: 0x001D09C0 File Offset: 0x001CEBC0
		// (set) Token: 0x06008513 RID: 34067 RVA: 0x001D09C8 File Offset: 0x001CEBC8
		public BewareArtillery BewareArtillery { get; set; }

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06008514 RID: 34068 RVA: 0x001D09D1 File Offset: 0x001CEBD1
		// (set) Token: 0x06008515 RID: 34069 RVA: 0x001D09D9 File Offset: 0x001CEBD9
		public BotFlashGrenade FlashGrenade { get; set; }

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06008516 RID: 34070 RVA: 0x001D09E2 File Offset: 0x001CEBE2
		// (set) Token: 0x06008517 RID: 34071 RVA: 0x001D09EA File Offset: 0x001CEBEA
		public GrenadeSuicideBotData GrenadeSuicide { get; set; }

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06008518 RID: 34072 RVA: 0x001D09F3 File Offset: 0x001CEBF3
		// (set) Token: 0x06008519 RID: 34073 RVA: 0x001D09FB File Offset: 0x001CEBFB
		public BotHealingBySomebody HealingBySomebody { get; set; }

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x0600851A RID: 34074 RVA: 0x001D0A04 File Offset: 0x001CEC04
		// (set) Token: 0x0600851B RID: 34075 RVA: 0x001D0A0C File Offset: 0x001CEC0C
		public BotPeacefulActions PeacefulActions { get; set; }

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x0600851C RID: 34076 RVA: 0x001D0A15 File Offset: 0x001CEC15
		// (set) Token: 0x0600851D RID: 34077 RVA: 0x001D0A1D File Offset: 0x001CEC1D
		public BotDeadBodyWork DeadBodyWork { get; set; }

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x0600851E RID: 34078 RVA: 0x001D0A26 File Offset: 0x001CEC26
		// (set) Token: 0x0600851F RID: 34079 RVA: 0x001D0A2E File Offset: 0x001CEC2E
		public BotMagazineChecker MagazineChecker { get; set; }

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x06008520 RID: 34080 RVA: 0x001D0A37 File Offset: 0x001CEC37
		// (set) Token: 0x06008521 RID: 34081 RVA: 0x001D0A3F File Offset: 0x001CEC3F
		public BotSmokeGrenade SmokeGrenade { get; set; }

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x06008522 RID: 34082 RVA: 0x001D0A48 File Offset: 0x001CEC48
		// (set) Token: 0x06008523 RID: 34083 RVA: 0x001D0A50 File Offset: 0x001CEC50
		public BotSuppressShoot SuppressShoot { get; set; }

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06008524 RID: 34084 RVA: 0x001D0A59 File Offset: 0x001CEC59
		// (set) Token: 0x06008525 RID: 34085 RVA: 0x001D0A61 File Offset: 0x001CEC61
		public BotSuppressStationary SuppressStationary { get; set; }

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06008526 RID: 34086 RVA: 0x001D0A6A File Offset: 0x001CEC6A
		// (set) Token: 0x06008527 RID: 34087 RVA: 0x001D0A72 File Offset: 0x001CEC72
		public BotEnemyChooser EnemyChooser { get; set; }

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06008528 RID: 34088 RVA: 0x001D0A7B File Offset: 0x001CEC7B
		// (set) Token: 0x06008529 RID: 34089 RVA: 0x001D0A83 File Offset: 0x001CEC83
		public BotGiftData GiftData { get; set; }

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x0600852A RID: 34090 RVA: 0x001D0A8C File Offset: 0x001CEC8C
		// (set) Token: 0x0600852B RID: 34091 RVA: 0x001D0A94 File Offset: 0x001CEC94
		public BotDangerPointsData DangerPointsData { get; set; }

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x0600852C RID: 34092 RVA: 0x001D0A9D File Offset: 0x001CEC9D
		// (set) Token: 0x0600852D RID: 34093 RVA: 0x001D0AA5 File Offset: 0x001CECA5
		public BotSuppressGrenade SuppressGrenade { get; set; }

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x0600852E RID: 34094 RVA: 0x001D0AAE File Offset: 0x001CECAE
		// (set) Token: 0x0600852F RID: 34095 RVA: 0x001D0AB6 File Offset: 0x001CECB6
		public BotBtrData BotBtrData { get; set; }

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06008530 RID: 34096 RVA: 0x001D0ABF File Offset: 0x001CECBF
		// (set) Token: 0x06008531 RID: 34097 RVA: 0x001D0AC7 File Offset: 0x001CECC7
		public ShootData ShootData { get; set; }

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x06008532 RID: 34098 RVA: 0x001D0AD0 File Offset: 0x001CECD0
		// (set) Token: 0x06008533 RID: 34099 RVA: 0x001D0AD8 File Offset: 0x001CECD8
		public BotEnemiesController EnemiesController { get; set; }

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06008534 RID: 34100 RVA: 0x001D0AE1 File Offset: 0x001CECE1
		// (set) Token: 0x06008535 RID: 34101 RVA: 0x001D0AE9 File Offset: 0x001CECE9
		public AimingManager AimingManager { get; set; }

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06008536 RID: 34102 RVA: 0x001D0AF2 File Offset: 0x001CECF2
		// (set) Token: 0x06008537 RID: 34103 RVA: 0x001D0AFA File Offset: 0x001CECFA
		public BotPlanDropItem PlanDropItem { get; set; }

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06008538 RID: 34104 RVA: 0x001D0B03 File Offset: 0x001CED03
		// (set) Token: 0x06008539 RID: 34105 RVA: 0x001D0B0B File Offset: 0x001CED0B
		public BotStandBy StandBy { get; set; }

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x0600853A RID: 34106 RVA: 0x001D0B14 File Offset: 0x001CED14
		// (set) Token: 0x0600853B RID: 34107 RVA: 0x001D0B1C File Offset: 0x001CED1C
		public BotHeadData HeadData { get; set; }

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x0600853C RID: 34108 RVA: 0x001D0B25 File Offset: 0x001CED25
		// (set) Token: 0x0600853D RID: 34109 RVA: 0x001D0B2D File Offset: 0x001CED2D
		public BotEatDrinkData EatDrinkData { get; set; }

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x0600853E RID: 34110 RVA: 0x001D0B36 File Offset: 0x001CED36
		// (set) Token: 0x0600853F RID: 34111 RVA: 0x001D0B3E File Offset: 0x001CED3E
		public BotSecondWeaponData SecondWeaponData { get; set; }

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06008540 RID: 34112 RVA: 0x001D0B47 File Offset: 0x001CED47
		// (set) Token: 0x06008541 RID: 34113 RVA: 0x001D0B4F File Offset: 0x001CED4F
		public BotMedecine Medecine { get; set; }

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x06008542 RID: 34114 RVA: 0x001D0B58 File Offset: 0x001CED58
		// (set) Token: 0x06008543 RID: 34115 RVA: 0x001D0B60 File Offset: 0x001CED60
		public RecoilData RecoilData { get; set; }

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06008544 RID: 34116 RVA: 0x001D0B69 File Offset: 0x001CED69
		// (set) Token: 0x06008545 RID: 34117 RVA: 0x001D0B71 File Offset: 0x001CED71
		public BotCallForHelp CallForHelp { get; set; }

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06008546 RID: 34118 RVA: 0x001D0B7A File Offset: 0x001CED7A
		// (set) Token: 0x06008547 RID: 34119 RVA: 0x001D0B82 File Offset: 0x001CED82
		public BotCalledData CalledData { get; set; }

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06008548 RID: 34120 RVA: 0x001D0B8B File Offset: 0x001CED8B
		// (set) Token: 0x06008549 RID: 34121 RVA: 0x001D0B93 File Offset: 0x001CED93
		public BotAmbushData Ambush { get; set; }

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x0600854A RID: 34122 RVA: 0x001D0B9C File Offset: 0x001CED9C
		// (set) Token: 0x0600854B RID: 34123 RVA: 0x001D0BA4 File Offset: 0x001CEDA4
		public BotFriendlyTilt FriendlyTilt { get; set; }

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x0600854C RID: 34124 RVA: 0x001D0BAD File Offset: 0x001CEDAD
		// (set) Token: 0x0600854D RID: 34125 RVA: 0x001D0BB5 File Offset: 0x001CEDB5
		public BotLootOpener LootOpener { get; set; }

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x0600854E RID: 34126 RVA: 0x001D0BBE File Offset: 0x001CEDBE
		// (set) Token: 0x0600854F RID: 34127 RVA: 0x001D0BC6 File Offset: 0x001CEDC6
		public BotCoversData Covers { get; set; }

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x06008550 RID: 34128 RVA: 0x001D0BCF File Offset: 0x001CEDCF
		// (set) Token: 0x06008551 RID: 34129 RVA: 0x001D0BD7 File Offset: 0x001CEDD7
		public BotWeaponManager WeaponManager { get; set; }

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x06008552 RID: 34130 RVA: 0x001D0BE0 File Offset: 0x001CEDE0
		// (set) Token: 0x06008553 RID: 34131 RVA: 0x001D0BE8 File Offset: 0x001CEDE8
		public BotTacticData Tactic { get; set; }

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06008554 RID: 34132 RVA: 0x001D0BF1 File Offset: 0x001CEDF1
		// (set) Token: 0x06008555 RID: 34133 RVA: 0x001D0BF9 File Offset: 0x001CEDF9
		public BotDoorOpener DoorOpener { get; set; }

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x06008556 RID: 34134 RVA: 0x001D0C02 File Offset: 0x001CEE02
		// (set) Token: 0x06008557 RID: 34135 RVA: 0x001D0C0A File Offset: 0x001CEE0A
		public BotGesture Gesture { get; set; }

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06008558 RID: 34136 RVA: 0x001D0C13 File Offset: 0x001CEE13
		// (set) Token: 0x06008559 RID: 34137 RVA: 0x001D0C1B File Offset: 0x001CEE1B
		public BotDangerArea DangerArea { get; set; }

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x0600855A RID: 34138 RVA: 0x001D0C24 File Offset: 0x001CEE24
		// (set) Token: 0x0600855B RID: 34139 RVA: 0x001D0C2C File Offset: 0x001CEE2C
		public BotAssaultDangerArea AssaultDangerArea { get; set; }

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x0600855C RID: 34140 RVA: 0x001D0C35 File Offset: 0x001CEE35
		// (set) Token: 0x0600855D RID: 34141 RVA: 0x001D0C3D File Offset: 0x001CEE3D
		public BotReceiver Receiver { get; set; }

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x0600855E RID: 34142 RVA: 0x001D0C46 File Offset: 0x001CEE46
		// (set) Token: 0x0600855F RID: 34143 RVA: 0x001D0C4E File Offset: 0x001CEE4E
		public BotItemTaker ItemTaker { get; set; }

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x06008560 RID: 34144 RVA: 0x001D0C57 File Offset: 0x001CEE57
		// (set) Token: 0x06008561 RID: 34145 RVA: 0x001D0C5F File Offset: 0x001CEE5F
		public BotExternalItemsController ExternalItemsController { get; set; }

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x06008562 RID: 34146 RVA: 0x001D0C68 File Offset: 0x001CEE68
		// (set) Token: 0x06008563 RID: 34147 RVA: 0x001D0C70 File Offset: 0x001CEE70
		public BotItemDropper ItemDropper { get; set; }

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x06008564 RID: 34148 RVA: 0x001D0C79 File Offset: 0x001CEE79
		// (set) Token: 0x06008565 RID: 34149 RVA: 0x001D0C81 File Offset: 0x001CEE81
		public BotSearchData SearchData { get; set; }

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x06008566 RID: 34150 RVA: 0x001D0C8A File Offset: 0x001CEE8A
		// (set) Token: 0x06008567 RID: 34151 RVA: 0x001D0C92 File Offset: 0x001CEE92
		public BotPersonalStats BotPersonalStats { get; set; }

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x06008568 RID: 34152 RVA: 0x001D0C9B File Offset: 0x001CEE9B
		// (set) Token: 0x06008569 RID: 34153 RVA: 0x001D0CA3 File Offset: 0x001CEEA3
		public BotShootFromPlace ShootFromPlace { get; set; }

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x0600856A RID: 34154 RVA: 0x001D0CAC File Offset: 0x001CEEAC
		// (set) Token: 0x0600856B RID: 34155 RVA: 0x001D0CB4 File Offset: 0x001CEEB4
		public BotWarnData WarnData { get; set; }

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x0600856C RID: 34156 RVA: 0x001D0CBD File Offset: 0x001CEEBD
		// (set) Token: 0x0600856D RID: 34157 RVA: 0x001D0CC5 File Offset: 0x001CEEC5
		public BotHearingSensor HearingSensor { get; set; }

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x0600856E RID: 34158 RVA: 0x001D0CCE File Offset: 0x001CEECE
		// (set) Token: 0x0600856F RID: 34159 RVA: 0x001D0CD6 File Offset: 0x001CEED6
		public BotRequestController BotRequestController { get; set; }

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x06008570 RID: 34160 RVA: 0x001D0CDF File Offset: 0x001CEEDF
		// (set) Token: 0x06008571 RID: 34161 RVA: 0x001D0CE7 File Offset: 0x001CEEE7
		public BotsController BotsController { get; set; }

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x06008572 RID: 34162 RVA: 0x001D0CF0 File Offset: 0x001CEEF0
		// (set) Token: 0x06008573 RID: 34163 RVA: 0x001D0CF8 File Offset: 0x001CEEF8
		public BifacialTransform MyHead { get; set; }

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x06008574 RID: 34164 RVA: 0x001D0D01 File Offset: 0x001CEF01
		// (set) Token: 0x06008575 RID: 34165 RVA: 0x001D0D09 File Offset: 0x001CEF09
		public DecisionQueue DecisionQueue { get; set; }

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x06008576 RID: 34166 RVA: 0x001D0D12 File Offset: 0x001CEF12
		// (set) Token: 0x06008577 RID: 34167 RVA: 0x001D0D1A File Offset: 0x001CEF1A
		public BotGameEventsData GameEventsData { get; set; }

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x06008578 RID: 34168 RVA: 0x001D0D23 File Offset: 0x001CEF23
		// (set) Token: 0x06008579 RID: 34169 RVA: 0x001D0D2B File Offset: 0x001CEF2B
		public AICorePoint StartCorePoint { get; set; }

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x0600857A RID: 34170 RVA: 0x001D0D34 File Offset: 0x001CEF34
		// (set) Token: 0x0600857B RID: 34171 RVA: 0x001D0D3C File Offset: 0x001CEF3C
		public GameDateTime GameDateTime { get; set; }

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x0600857C RID: 34172 RVA: 0x001D0D45 File Offset: 0x001CEF45
		// (set) Token: 0x0600857D RID: 34173 RVA: 0x001D0D4D File Offset: 0x001CEF4D
		public Vector2 Lean { get; set; }

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x0600857E RID: 34174 RVA: 0x001D0D56 File Offset: 0x001CEF56
		public Vector3? Destination
		{
			get
			{
				return this.Mover.TargetPoint;
			}
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x0600857F RID: 34175 RVA: 0x001D0D63 File Offset: 0x001CEF63
		// (set) Token: 0x06008580 RID: 34176 RVA: 0x001D0D6B File Offset: 0x001CEF6B
		public BotAttackManager BotAttackManager { get; set; }

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x06008581 RID: 34177 RVA: 0x001D0D74 File Offset: 0x001CEF74
		// (set) Token: 0x06008582 RID: 34178 RVA: 0x001D0D7C File Offset: 0x001CEF7C
		public BotMover Mover { get; set; }

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x06008583 RID: 34179 RVA: 0x001D0D85 File Offset: 0x001CEF85
		// (set) Token: 0x06008584 RID: 34180 RVA: 0x001D0D8D File Offset: 0x001CEF8D
		public BotTalk BotTalk { get; set; }

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x06008585 RID: 34181 RVA: 0x001D0D96 File Offset: 0x001CEF96
		// (set) Token: 0x06008586 RID: 34182 RVA: 0x001D0D9E File Offset: 0x001CEF9E
		public IGetProfileData SpawnProfileData { get; set; }

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x06008587 RID: 34183 RVA: 0x001D0DA7 File Offset: 0x001CEFA7
		public AITaskManager AITaskManager
		{
			get
			{
				return this.BotsController.AiTaskManager;
			}
		}

		// Token: 0x140001D6 RID: 470
		// (add) Token: 0x06008588 RID: 34184 RVA: 0x004894D4 File Offset: 0x004876D4
		// (remove) Token: 0x06008589 RID: 34185 RVA: 0x0048950C File Offset: 0x0048770C
		public event Action<EBotState> OnBotStateChange;

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x0600858A RID: 34186 RVA: 0x001D0DB4 File Offset: 0x001CEFB4
		// (set) Token: 0x0600858B RID: 34187 RVA: 0x001D0DBC File Offset: 0x001CEFBC
		public BotsGroup BotsGroup { get; set; }

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x0600858C RID: 34188 RVA: 0x001D0DC5 File Offset: 0x001CEFC5
		// (set) Token: 0x0600858D RID: 34189 RVA: 0x001D0DCD File Offset: 0x001CEFCD
		public EBotState BotState
		{
			get
			{
				return this._botState;
			}
			set
			{
				this._botState = value;
				if (this.OnBotStateChange != null)
				{
					this.OnBotStateChange(this._botState);
				}
			}
		}

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x0600858E RID: 34190 RVA: 0x00489544 File Offset: 0x00487744
		public BifacialTransform Fireport
		{
			get
			{
				if (this.GetPlayer.MultiBarrelFireports != null && this.GetPlayer.MultiBarrelFireports.Length != 0)
				{
					return this.GetPlayer.MultiBarrelFireports[0];
				}
				if (this.GetPlayer.Fireport != null)
				{
					return this.GetPlayer.Fireport;
				}
				return this.WeaponRoot;
			}
		}

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x0600858F RID: 34191 RVA: 0x001D0DEF File Offset: 0x001CEFEF
		public bool CanSprintPlayer
		{
			get
			{
				return this.GetPlayer.Physical.CanSprint;
			}
		}

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06008590 RID: 34192 RVA: 0x001D0E01 File Offset: 0x001CF001
		[Obsolete("Use Player.Transform instead!", true)]
		public new Transform transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x06008591 RID: 34193 RVA: 0x001D0E09 File Offset: 0x001CF009
		// (set) Token: 0x06008592 RID: 34194 RVA: 0x001D0E11 File Offset: 0x001CF011
		public PatrollingData PatrollingData { get; set; }

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x06008593 RID: 34195 RVA: 0x001D0E1A File Offset: 0x001CF01A
		public Vector3 Position
		{
			get
			{
				return this.Transform.position;
			}
		}

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x06008594 RID: 34196 RVA: 0x001D0E27 File Offset: 0x001CF027
		public string GroupId
		{
			get
			{
				return this.Profile.Info.GroupId;
			}
		}

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x06008595 RID: 34197 RVA: 0x001D0E39 File Offset: 0x001CF039
		public string TeamId
		{
			get
			{
				return this.Profile.Info.TeamId;
			}
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x06008596 RID: 34198 RVA: 0x001D0E4B File Offset: 0x001CF04B
		public string Infiltration
		{
			get
			{
				return this.Profile.Info.EntryPoint;
			}
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x06008597 RID: 34199 RVA: 0x001D0E5D File Offset: 0x001CF05D
		public string AccountId
		{
			get
			{
				return this.Profile.AccountId;
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x06008598 RID: 34200 RVA: 0x001D0E6A File Offset: 0x001CF06A
		// (set) Token: 0x06008599 RID: 34201 RVA: 0x001D0E72 File Offset: 0x001CF072
		public string ProfileId { get; set; }

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x0600859A RID: 34202 RVA: 0x001D0E7B File Offset: 0x001CF07B
		// (set) Token: 0x0600859B RID: 34203 RVA: 0x001D0E83 File Offset: 0x001CF083
		public int Id { get; set; }

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x0600859C RID: 34204 RVA: 0x001D0E8C File Offset: 0x001CF08C
		public EPlayerSide Side
		{
			get
			{
				return this.GetPlayer.Profile.Info.Side;
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x0600859D RID: 34205 RVA: 0x001D0EA3 File Offset: 0x001CF0A3
		public BifacialTransform Transform
		{
			get
			{
				return this.GetPlayer.PlayerBones.BodyTransform;
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x0600859E RID: 34206 RVA: 0x001D0EB5 File Offset: 0x001CF0B5
		public BifacialTransform WeaponRoot
		{
			get
			{
				return this.GetPlayer.PlayerBones.WeaponRoot;
			}
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x0600859F RID: 34207 RVA: 0x001D0EC7 File Offset: 0x001CF0C7
		public IHealthController HealthController
		{
			get
			{
				return this.GetPlayer.HealthController;
			}
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x060085A0 RID: 34208 RVA: 0x001D0ED4 File Offset: 0x001CF0D4
		public PlayerBones PlayerBones
		{
			get
			{
				return this.GetPlayer.PlayerBones;
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x060085A1 RID: 34209 RVA: 0x001D0EE1 File Offset: 0x001CF0E1
		public Profile Profile
		{
			get
			{
				return this.GetPlayer.Profile;
			}
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x060085A2 RID: 34210 RVA: 0x001D0EEE File Offset: 0x001CF0EE
		public InventoryController InventoryController
		{
			get
			{
				return this.GetPlayer.InventoryController;
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x060085A3 RID: 34211 RVA: 0x001D0EFB File Offset: 0x001CF0FB
		public IPlayerSearchController SearchController
		{
			get
			{
				return this.GetPlayer.SearchController;
			}
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x060085A4 RID: 34212 RVA: 0x001D0F08 File Offset: 0x001CF108
		// (set) Token: 0x060085A5 RID: 34213 RVA: 0x001D0F10 File Offset: 0x001CF110
		public BotZone SpawnBotZone { get; set; }

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x060085A6 RID: 34214 RVA: 0x001D0F19 File Offset: 0x001CF119
		// (set) Token: 0x060085A7 RID: 34215 RVA: 0x001D0F21 File Offset: 0x001CF121
		public Player GetPlayer { get; set; }

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x060085A8 RID: 34216 RVA: 0x001D0F2A File Offset: 0x001CF12A
		public IAIData AIData
		{
			get
			{
				return this.GetPlayer.AIData;
			}
		}

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x060085A9 RID: 34217 RVA: 0x001D0F37 File Offset: 0x001CF137
		public bool IsAI
		{
			get
			{
				return this.AIData != null && this.AIData.IsAI;
			}
		}

		// Token: 0x060085AA RID: 34218 RVA: 0x001D0F4E File Offset: 0x001CF14E
		public void OnDeserializeFromServer(byte channelId, IDataReader reader)
		{
		}

		// Token: 0x060085AB RID: 34219 RVA: 0x001D0F50 File Offset: 0x001CF150
		public RadioTransmitterRecodableComponent FindRadioTransmitter()
		{
			return null;
		}

		// Token: 0x060085AC RID: 34220 RVA: 0x001D0F53 File Offset: 0x001CF153
		public CultistAmuletItemClass FindCultistAmulet()
		{
			return null;
		}

		// Token: 0x060085AD RID: 34221 RVA: 0x001D0F56 File Offset: 0x001CF156
		public bool HasMarkOfUnknown(out MarkOfUnknownItemClass markOfUnknown)
		{
			markOfUnknown = null;
			return false;
		}

		// Token: 0x140001D7 RID: 471
		// (add) Token: 0x060085AE RID: 34222 RVA: 0x0048959C File Offset: 0x0048779C
		// (remove) Token: 0x060085AF RID: 34223 RVA: 0x004895D4 File Offset: 0x004877D4
		public event Action<IPlayer> OnIPlayerDeadOrUnspawn;

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x060085B0 RID: 34224 RVA: 0x001D0F5C File Offset: 0x001CF15C
		// (set) Token: 0x060085B1 RID: 34225 RVA: 0x001D0F64 File Offset: 0x001CF164
		public bool IsInBufferZone { get; set; }

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x060085B2 RID: 34226 RVA: 0x001D0F6D File Offset: 0x001CF16D
		// (set) Token: 0x060085B3 RID: 34227 RVA: 0x001D0F75 File Offset: 0x001CF175
		public EPlayerBtrState BtrState { get; set; }

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x060085B4 RID: 34228 RVA: 0x001D0F7E File Offset: 0x001CF17E
		public bool StateIsSuitableForHandInput
		{
			get
			{
				return this.GetPlayer.StateIsSuitableForHandInput;
			}
		}

		// Token: 0x060085B5 RID: 34229 RVA: 0x001D0F8B File Offset: 0x001CF18B
		public void SetInteractInHands(EInteraction interaction)
		{
			this.GetPlayer.MovementContext.SetInteractInHands(interaction);
		}

		// Token: 0x060085B6 RID: 34230 RVA: 0x001D0F9E File Offset: 0x001CF19E
		public void PlantItemLocalOnly(Item item, string zone)
		{
			this.GetPlayer.PlantItemLocalOnly(item, zone);
		}

		// Token: 0x060085B7 RID: 34231 RVA: 0x001D0FAD File Offset: 0x001CF1AD
		public void UpdateInteractionCast()
		{
			this.GetPlayer.UpdateInteractionCast();
		}

		// Token: 0x060085B8 RID: 34232 RVA: 0x001D0FBA File Offset: 0x001CF1BA
		public void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate)
		{
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x060085B9 RID: 34233 RVA: 0x001D0FBC File Offset: 0x001CF1BC
		public Vector2 Rotation
		{
			get
			{
				return this.GetPlayer.Rotation;
			}
		}

		// Token: 0x060085BA RID: 34234 RVA: 0x001D0FC9 File Offset: 0x001CF1C9
		public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
		{
			return this.GetPlayer.PlayerColliderPointOnCenterAxis(relativeHeight);
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x060085BB RID: 34235 RVA: 0x001D0FD7 File Offset: 0x001CF1D7
		public Vector3 Velocity
		{
			get
			{
				return this.GetPlayer.Velocity;
			}
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x060085BC RID: 34236 RVA: 0x001D0FE4 File Offset: 0x001CF1E4
		public byte ChannelIndex { get; }

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x060085BD RID: 34237 RVA: 0x001D0FEC File Offset: 0x001CF1EC
		public bool IsYourPlayer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x060085BE RID: 34238 RVA: 0x001D0FEF File Offset: 0x001CF1EF
		public ICharacterController CharacterController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x060085BF RID: 34239 RVA: 0x001D0FF2 File Offset: 0x001CF1F2
		public PlayerBody PlayerBody
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x060085C0 RID: 34240 RVA: 0x001D0FF5 File Offset: 0x001CF1F5
		public PlayerLoyaltyData Loyalty
		{
			get
			{
				return this.GetPlayer.Loyalty;
			}
		}

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x060085C1 RID: 34241 RVA: 0x001D1002 File Offset: 0x001CF202
		public Dictionary<BodyPartType, EnemyPart> MainParts
		{
			get
			{
				return this.GetPlayer.MainParts;
			}
		}

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x060085C2 RID: 34242 RVA: 0x001D100F File Offset: 0x001CF20F
		public Vector3 LookDirection
		{
			get
			{
				return this.GetPlayer.LookDirection;
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x060085C3 RID: 34243 RVA: 0x001D101C File Offset: 0x001CF21C
		// (set) Token: 0x060085C4 RID: 34244 RVA: 0x001D1024 File Offset: 0x001CF224
		public bool IsDead { get; set; }

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x060085C5 RID: 34245 RVA: 0x001D102D File Offset: 0x001CF22D
		public bool HasPathAndNotComplete
		{
			get
			{
				return this.Mover.HasPathAndNoComplete;
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x060085C6 RID: 34246 RVA: 0x001D103A File Offset: 0x001CF23A
		public Player.EUpdateMode ArmsUpdateMode
		{
			get
			{
				return this.GetPlayer.ArmsUpdateMode;
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x060085C7 RID: 34247 RVA: 0x001D1047 File Offset: 0x001CF247
		public EUpdateQueue ArmsUpdateQueue
		{
			get
			{
				return this.GetPlayer.ArmsUpdateQueue;
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x060085C8 RID: 34248 RVA: 0x001D1054 File Offset: 0x001CF254
		public ECameraType VisibleToCameraType { get; }

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x060085C9 RID: 34249 RVA: 0x001D105C File Offset: 0x001CF25C
		public bool IsVisibleToCamera { get; } = 1;

		// Token: 0x060085CA RID: 34250 RVA: 0x001D1064 File Offset: 0x001CF264
		public void SayGroupAboutEnemy(IPlayer person, Vector3? partPos = null)
		{
		}

		// Token: 0x060085CB RID: 34251 RVA: 0x001D1066 File Offset: 0x001CF266
		public void GoToPoint(CustomNavigationPoint targetPoint)
		{
			this.Mover.GoToPoint(targetPoint, false, false);
		}

		// Token: 0x060085CC RID: 34252 RVA: 0x0048960C File Offset: 0x0048780C
		public static BotOwner Create(Player player, GameObject behaviourTreePrefab, GameDateTime gameDataTime, BotsController botsController, bool isLocalGame, AICorePoint corePointId)
		{
			player.ProceduralWeaponAnimation.Mask = EProceduralAnimationMask.DrawDown;
			BotDifficulty difficulty;
			WildSpawnType role;
			if (player.Profile.Info != null && player.Profile.Info.Settings != null)
			{
				difficulty = player.Profile.Info.Settings.BotDifficulty;
				role = player.Profile.Info.Settings.Role;
			}
			else
			{
				difficulty = BotDifficulty.normal;
				role = WildSpawnType.assault;
			}
			BotDifficultySettingsClass settings = Singleton<GClass620>.Instance.GetSettings(difficulty, role, botsController.IsPvE);
			BotOwner botOwner = player.gameObject.AddComponent<BotOwner>();
			botOwner._isLocalGame = isLocalGame;
			botOwner.Settings = settings;
			botOwner.StartCorePoint = corePointId;
			botOwner.BotTalk = new BotTalk(botOwner);
			botOwner.Tactic = new BotTacticData(botOwner);
			botOwner.name = string.Format("Bot{0}", ++BotOwner.BotCount);
			player.SetOwnerToAIData(botOwner);
			botOwner.ENEMY_LOOK_AT_ME = Mathf.Cos(botOwner.Settings.FileSettings.Mind.ENEMY_LOOK_AT_ME_ANG * 0.017453292f);
			botOwner.BotsController = botsController;
			botOwner.GetPlayer = player;
			botOwner.Id = player.Id;
			botOwner.ProfileId = player.Profile.Id;
			botOwner.GetPlayer.ActiveHealthController.SetDamageCoeff(botOwner.Settings.FileSettings.Core.DamageCoeff);
			botOwner.MyHead = player.PlayerBones.Head;
			botOwner.Brain = new StandartBotBrain(botOwner);
			botOwner.DecisionProxy = new GClass410(botOwner);
			botOwner.DecisionQueue = new DecisionQueue(botOwner);
			botOwner.BotLight = new BotLight(botOwner);
			botOwner.BotTurnAwayLight = new BotTurnAwayLight(botOwner);
			botOwner.LookData = LookData.Create(botOwner);
			botOwner.HeadData = new BotHeadData(botOwner);
			botOwner.WarnData = new BotWarnData(botOwner);
			botOwner.NavMeshCutterController = new BotNavMeshCutterController(botOwner);
			botOwner.GrenadeSuicide = new GrenadeSuicideBotData(botOwner);
			botOwner.EatDrinkData = new BotEatDrinkData(botOwner);
			botOwner.SecondWeaponData = new BotSecondWeaponData(botOwner);
			botOwner.MagazineChecker = new BotMagazineChecker(botOwner);
			botOwner.VoxelesPersonalData = new BotVoxelesPersonalData(botOwner);
			botOwner.FriendlyTilt = new BotFriendlyTilt(botOwner);
			botOwner.Exfiltration = new BotExfiltrationData(botOwner);
			botOwner.GoalCulculator = new BotCalcGoal(botOwner);
			botOwner.PlanDropItem = new BotPlanDropItem(botOwner);
			botOwner.ItemTaker = new BotItemTaker(botOwner);
			botOwner.NeutralsCheskData = new BotNeutralsCheskData(botOwner);
			botOwner.CoverSearchInfo = new BotCoverSearchInfo(botOwner);
			botOwner.ExternalItemsController = new BotExternalItemsController(botOwner);
			botOwner.PeaceHardAim = new BotPeaceHardAim(botOwner);
			botOwner.PeaceLook = new BotPeaceLook(botOwner);
			botOwner.MoveToEnemyData = new BotMoveToEnemyData(botOwner);
			botOwner.DangerArea = new BotDangerArea(botOwner);
			botOwner.BewareArtillery = new BewareArtillery(botOwner);
			botOwner.AssaultDangerArea = new BotAssaultDangerArea(botOwner);
			botOwner.ItemDropper = new BotItemDropper(botOwner);
			botOwner.RandomPlanItemDropper = BotRandomPlanItemDropper.Create(botOwner);
			botOwner.PlayerFollowData = new BotPlayerFollowData(botOwner);
			botOwner.LoyaltyData = new BotLoyaltyData(botOwner);
			botOwner.MinesData = new BotMinesData(botOwner);
			botOwner.AssaultBuildingData = new BotAssaultBuildingData(botOwner);
			botOwner.FindPlaceToShoot = new FindPlaceToShootManager(botOwner);
			botOwner.GoToSomePointData = new BotGoToPointData(botOwner);
			botOwner.FriendChecker = new BotFriendChecker(botOwner, botsController.Bots.GetConnector());
			botOwner.PeacefulActions = new BotPeacefulActions(botOwner);
			botOwner.Covers = new BotCoversData(botOwner);
			botOwner.StandBy = new BotStandBy(botOwner);
			botOwner.EnemyLookData = new BotEnemyLookData(botOwner, true);
			botOwner.HealingBySomebody = new BotHealingBySomebody(botOwner);
			botOwner.Medecine = new BotMedecine(botOwner);
			botOwner.LeaveData = new BotLeaveData(botOwner);
			botOwner.BotFollower = BotFollower.Create(botOwner);
			botOwner.UnityEditorRunChecker = new BotUnityEditorRunChecker(botOwner);
			botOwner.EnemiesController = BotEnemiesController.Create(botOwner);
			botOwner.Boss = new BotBoss(botOwner);
			botOwner.DoorOpener = new BotDoorOpener(botOwner);
			botOwner.RecoilData = new RecoilData(botOwner);
			botOwner.LootOpener = new BotLootOpener(botOwner);
			botOwner.DeadBodyWork = new BotDeadBodyWork(botOwner);
			botOwner.WeaponManager = new BotWeaponManager(botOwner);
			botOwner.AimingManager = new AimingManager(botOwner);
			botOwner.BotRun = new BotRun(botOwner);
			botOwner.HealAnotherTarget = new BotHealAnotherTarget(botOwner);
			botOwner.Steering = BotSteering.Create(botOwner);
			botOwner.ShootData = new ShootData(botOwner, botOwner.RecoilData);
			botOwner.DeadBodyData = new DeadBodyData(botOwner);
			botOwner.BotLay = new BotLay(botOwner);
			botOwner.Tilt = new BotTilt(botOwner);
			botOwner.GoToSomePointData = new BotGoToPointData(botOwner);
			botOwner.Receiver = new BotReceiver(botOwner);
			botOwner.NightVision = new BotNightVisionData(botOwner);
			botOwner.SearchData = BotSearchData.Create(botOwner);
			botOwner.GoToSomePointData = new BotGoToPointData(botOwner);
			botOwner.Gesture = new BotGesture(botOwner);
			botOwner.GameDateTime = gameDataTime;
			botOwner.LookSensor = new LookSensor(botOwner);
			botOwner.BotAttackManager = new BotAttackManager(botOwner);
			botOwner.HearingSensor = new BotHearingSensor(botOwner);
			botOwner.BotRequestController = new BotRequestController(botOwner);
			botOwner.BotPersonalStats = new BotPersonalStats();
			botOwner.ShootFromPlace = new BotShootFromPlace(botOwner);
			botOwner.DebugMemory = new GClass402(botOwner);
			botOwner.BewarePlantedMine = new BotBewarePlantedMine(botOwner);
			botOwner.BotAvoidDangerPlaces = new BotAvoidDangerPlaces(botOwner);
			botOwner.BewareGrenade = new BotBewareGrenade(botOwner);
			botOwner.BewareBTR = new BotBewareBTR(botOwner);
			botOwner.ArtilleryDangerPlace = new ArtilleryDangerPlace(botOwner);
			botOwner.FlashGrenade = new BotFlashGrenade(botOwner);
			botOwner.NearDoorData = new BotNearDoorData(botOwner);
			botOwner.DogFight = new BotDogFight(botOwner);
			botOwner.GrenadeToPortal = new BotGrenadeToPortal(botOwner);
			botOwner.CallForHelp = new BotCallForHelp(botOwner);
			botOwner.CalledData = new BotCalledData(botOwner);
			botOwner.Ambush = new BotAmbushData(botOwner);
			botOwner.PriorityAxeTarget = new BotPriorityAxeTarget(botOwner);
			botOwner.SmokeGrenade = new BotSmokeGrenade(botOwner);
			botOwner.SuppressShoot = new BotSuppressShoot(botOwner);
			botOwner.SuppressGrenade = new BotSuppressGrenade(botOwner);
			botOwner.BotBtrData = new BotBtrData(botOwner);
			botOwner.SuppressStationary = new BotSuppressStationary(botOwner);
			botOwner.DangerPointsData = new BotDangerPointsData(botOwner);
			botOwner.EnemyChooser = BotEnemyChooser.Create(botOwner);
			botOwner.GiftData = new BotGiftData(botOwner);
			if (botOwner.Settings.FileSettings.Move.ETERNITY_STAMINA)
			{
				botOwner.GetPlayer.Physical.Stamina.ForceMode = true;
				botOwner.GetPlayer.Physical.HandsStamina.ForceMode = true;
			}
			return botOwner;
		}

		// Token: 0x060085CD RID: 34253 RVA: 0x00489C48 File Offset: 0x00487E48
		public void PreActivate(BotZone zone, GameDateTime time, BotsGroup group, AICoversData covers, bool autoActivate = true)
		{
			this._preActivateTime = Time.time;
			this.GameDateTime = time;
			this.BotsGroup = group;
			this.LookSensor.UpdateZoneValue(zone);
			this.Covers.Init();
			this.Mover = BotMover.Create(this, covers);
			this.WeaponManager.PreActivate();
			this.Memory = new BotMemoryClass(this, this.BotsGroup);
			this.PatrollingData = new PatrollingData(this);
			this.GameEventsData = new BotGameEventsData(this);
			this.method_4();
			this.DebugMemory.Init();
			this.method_0();
			if (autoActivate)
			{
				this.BotState = EBotState.PreActive;
			}
			this.SpawnBotZone = zone;
		}

		// Token: 0x060085CE RID: 34254 RVA: 0x001D1077 File Offset: 0x001CF277
		public void PostActivate()
		{
			if (this.BotState == EBotState.NonActive)
			{
				this.BotState = EBotState.PreActive;
			}
		}

		// Token: 0x060085CF RID: 34255 RVA: 0x00489CF4 File Offset: 0x00487EF4
		public void method_0()
		{
			Collider collider = this.GetPlayer.CharacterController.GetCollider();
			foreach (BotOwner botOwner in this.BotsGroup.BotGame.BotsController.Bots.BotOwners)
			{
				EFTPhysicsClass.IgnoreCollision(botOwner.GetPlayer.CharacterController.GetCollider(), collider, true);
			}
		}

		// Token: 0x060085D0 RID: 34256 RVA: 0x00489D78 File Offset: 0x00487F78
		[CanBeNull]
		public ShootPointClass CurrentEnemyTargetPosition(bool sensPosition)
		{
			if (this.Memory.GoalEnemy == null)
			{
				return null;
			}
			Vector3 point;
			if (sensPosition)
			{
				point = this.Memory.GoalEnemy.EnemyLastPosition + BotOwner.STAY_HEIGHT;
			}
			else
			{
				point = this.Memory.GoalEnemy.GetBodyPartPosition();
			}
			return new ShootPointClass(point, 1f);
		}

		// Token: 0x060085D1 RID: 34257 RVA: 0x001D1088 File Offset: 0x001CF288
		public void method_1(Func<int, bool> condition, IPlayer person)
		{
			this.BotsGroup.RemoveInfo(person);
			if (this.Memory.GoalEnemy.Person.Id == person.Id)
			{
				this.Memory.GoalEnemy = null;
			}
		}

		// Token: 0x060085D2 RID: 34258 RVA: 0x001D10BF File Offset: 0x001CF2BF
		public void Sprint(bool val, bool withDebugCallback = true)
		{
			if (val)
			{
				this.SetPose(1f);
				this.AimingManager.CurrentAiming.LoseTarget();
			}
			this.Mover.Sprint(val, withDebugCallback);
		}

		// Token: 0x060085D3 RID: 34259 RVA: 0x001D10EC File Offset: 0x001CF2EC
		public void method_2()
		{
			this.GetPlayer.OnPlayerDead += this.method_3;
			this.GetPlayer.BeingHitAction += this.method_9;
		}

		// Token: 0x060085D4 RID: 34260 RVA: 0x001D111C File Offset: 0x001CF31C
		public void method_3(Player player, IPlayer lastAggressor, DamageInfoStruct lastDamageInfo, EBodyPart lastBodyPart)
		{
			if (lastAggressor != null)
			{
				this.BotsGroup.ReportAboutEnemy(lastAggressor, EEnemyPartVisibleType.Visible, this);
				this.method_9(lastDamageInfo, EBodyPart.Chest, 0f);
			}
		}

		// Token: 0x060085D5 RID: 34261 RVA: 0x00489DD0 File Offset: 0x00487FD0
		public void method_4()
		{
			this.GetPlayer.HealthController.ApplyDamageEvent += this.method_7;
			this.GetPlayer.HealthController.DiedEvent += this.method_6;
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.OnBodyBotDead += this.method_5;
			}
		}

		// Token: 0x060085D6 RID: 34262 RVA: 0x00489E34 File Offset: 0x00488034
		public void method_5(Vector3 obj)
		{
			if (!this.HealthController.IsAlive)
			{
				return;
			}
			if (this.Memory.IsPeace)
			{
				float sqrMagnitude = (obj - this.Transform.position).sqrMagnitude;
				if (sqrMagnitude < 1f)
				{
					return;
				}
				if (sqrMagnitude < this.Settings.FileSettings.Hearing.DEAD_BODY_SOUND_RAD)
				{
					this.BotsGroup.AddPointToSearch(obj, 80f, this, true, true);
				}
			}
		}

		// Token: 0x060085D7 RID: 34263 RVA: 0x00489EAC File Offset: 0x004880AC
		public void method_6(EDamageType damageType)
		{
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Vector3 position = this.Transform.position;
				Singleton<BotEventHandler>.Instance.DeadBodySound(position);
			}
			if (this.WeaponManager.Stationary.CurLink != null)
			{
				this.WeaponManager.Stationary.CurLink.DeathAtStationary();
			}
			this.BotsController.BotDied(this);
			this.BotPersonalStats.Death(damageType);
			this.Dispose();
			this.IsDead = true;
			this.BotsGroup.BotZone.ZoneDangerAreas.BotDied(this.Position);
			if (this._botDiedCallback != null)
			{
				this._botDiedCallback(this);
				return;
			}
			Debug.LogError("bot die but have problems: _botState:" + this._botState.ToString());
		}

		// Token: 0x060085D8 RID: 34264 RVA: 0x00489F7C File Offset: 0x0048817C
		public void Dispose()
		{
			this.OnBotStateChange = null;
			float time = Time.time;
			if (this._botState == EBotState.PreActive)
			{
				return;
			}
			this.BotState = EBotState.Disposed;
			try
			{
				StandartBotBrain brain = this.Brain;
				if (brain != null)
				{
					brain.Dispose();
				}
				ArtilleryDangerPlace artilleryDangerPlace = this.ArtilleryDangerPlace;
				if (artilleryDangerPlace != null)
				{
					artilleryDangerPlace.Dispose();
				}
				IAIData aidata = this.AIData;
				if (aidata != null)
				{
					AIDataRequestController askRequests = aidata.AskRequests;
					if (askRequests != null)
					{
						askRequests.DisposeAll(null);
					}
				}
				BotMover mover = this.Mover;
				if (mover != null)
				{
					mover.Dispose();
				}
				BotSuppressGrenade suppressGrenade = this.SuppressGrenade;
				if (suppressGrenade != null)
				{
					suppressGrenade.Dispose();
				}
				BotSuppressShoot suppressShoot = this.SuppressShoot;
				if (suppressShoot != null)
				{
					suppressShoot.Dispose();
				}
				BotSuppressStationary suppressStationary = this.SuppressStationary;
				if (suppressStationary != null)
				{
					suppressStationary.Dispose();
				}
				BotLay botLay = this.BotLay;
				if (botLay != null)
				{
					botLay.Dispose();
				}
				BotAssaultBuildingData assaultBuildingData = this.AssaultBuildingData;
				if (assaultBuildingData != null)
				{
					assaultBuildingData.Dispose();
				}
				BotLoyaltyData loyaltyData = this.LoyaltyData;
				if (loyaltyData != null)
				{
					loyaltyData.Dispose();
				}
				BotBoss boss = this.Boss;
				if (boss != null)
				{
					boss.Dispose();
				}
				BotTacticData tactic = this.Tactic;
				if (tactic != null)
				{
					tactic.Dispose();
				}
				BotFriendlyTilt friendlyTilt = this.FriendlyTilt;
				if (friendlyTilt != null)
				{
					friendlyTilt.Dispose();
				}
				BotExternalItemsController externalItemsController = this.ExternalItemsController;
				if (externalItemsController != null)
				{
					externalItemsController.Dispose();
				}
				BotDangerArea dangerArea = this.DangerArea;
				if (dangerArea != null)
				{
					dangerArea.Dispose();
				}
				BotLeaveData leaveData = this.LeaveData;
				if (leaveData != null)
				{
					leaveData.Dispose();
				}
				BotEnemyChooser enemyChooser = this.EnemyChooser;
				if (enemyChooser != null)
				{
					enemyChooser.Dispose();
				}
				BotCoversData covers = this.Covers;
				if (covers != null)
				{
					covers.Dispose();
				}
				GClass402 debugMemory = this.DebugMemory;
				if (debugMemory != null)
				{
					debugMemory.Dispose();
				}
				BotSearchData searchData = this.SearchData;
				if (searchData != null)
				{
					searchData.Dispose();
				}
				BotPlayerFollowData playerFollowData = this.PlayerFollowData;
				if (playerFollowData != null)
				{
					playerFollowData.Dispose();
				}
				LookSensor lookSensor = this.LookSensor;
				if (lookSensor != null)
				{
					lookSensor.Dispose();
				}
				BotWarnData warnData = this.WarnData;
				if (warnData != null)
				{
					warnData.Dispose();
				}
			}
			catch (Exception)
			{
			}
			try
			{
				BotWeaponManager weaponManager = this.WeaponManager;
				if (weaponManager != null)
				{
					weaponManager.Dispose();
				}
				BotUnityEditorRunChecker unityEditorRunChecker = this.UnityEditorRunChecker;
				if (unityEditorRunChecker != null)
				{
					unityEditorRunChecker.Dispose();
				}
				BotMedecine medecine = this.Medecine;
				if (medecine != null)
				{
					medecine.Dispose();
				}
				BotNavMeshCutterController navMeshCutterController = this.NavMeshCutterController;
				if (navMeshCutterController != null)
				{
					navMeshCutterController.Dispose();
				}
				BotFlashGrenade flashGrenade = this.FlashGrenade;
				if (flashGrenade != null)
				{
					flashGrenade.Dispose();
				}
				PatrollingData patrollingData = this.PatrollingData;
				if (patrollingData != null)
				{
					patrollingData.Dispose();
				}
				BotPeacefulActions peacefulActions = this.PeacefulActions;
				if (peacefulActions != null)
				{
					peacefulActions.Dispose();
				}
				BotEnemiesController enemiesController = this.EnemiesController;
				if (enemiesController != null)
				{
					enemiesController.Dispose();
				}
				BotFollower botFollower = this.BotFollower;
				if (botFollower != null)
				{
					botFollower.Dispose();
				}
				ShootData shootData = this.ShootData;
				if (shootData != null)
				{
					shootData.Dispose();
				}
				BotMinesData minesData = this.MinesData;
				if (minesData != null)
				{
					minesData.Dispose();
				}
				BotRequestController botRequestController = this.BotRequestController;
				if (botRequestController != null)
				{
					botRequestController.Dispose();
				}
				BotEatDrinkData eatDrinkData = this.EatDrinkData;
				if (eatDrinkData != null)
				{
					eatDrinkData.Dispose();
				}
				BotPeaceHardAim peaceHardAim = this.PeaceHardAim;
				if (peaceHardAim != null)
				{
					peaceHardAim.Dispose();
				}
				BotItemTaker itemTaker = this.ItemTaker;
				if (itemTaker != null)
				{
					itemTaker.Dispose();
				}
				BotGiftData giftData = this.GiftData;
				if (giftData != null)
				{
					giftData.Dispose();
				}
				BotRandomPlanItemDropper randomPlanItemDropper = this.RandomPlanItemDropper;
				if (randomPlanItemDropper != null)
				{
					randomPlanItemDropper.Dispose();
				}
				BotGiftData giftData2 = this.GiftData;
				if (giftData2 != null)
				{
					giftData2.Dispose();
				}
				BotCalledData calledData = this.CalledData;
				if (calledData != null)
				{
					calledData.Dispose();
				}
				BotBewarePlantedMine bewarePlantedMine = this.BewarePlantedMine;
				if (bewarePlantedMine != null)
				{
					bewarePlantedMine.Dispose();
				}
				BotNeutralsCheskData neutralsCheskData = this.NeutralsCheskData;
				if (neutralsCheskData != null)
				{
					neutralsCheskData.Dispose();
				}
			}
			catch (Exception)
			{
			}
			try
			{
				this.method_8();
			}
			catch (Exception)
			{
			}
			try
			{
				PatrollingData patrollingData2 = this.PatrollingData;
				if (patrollingData2 != null)
				{
					patrollingData2.Disable();
				}
				Collider[] componentsInChildren = base.GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].isTrigger = false;
				}
				this.BotState = EBotState.NonActive;
				BotHearingSensor hearingSensor = this.HearingSensor;
				if (hearingSensor != null)
				{
					hearingSensor.Dispose();
				}
				BotReceiver receiver = this.Receiver;
				if (receiver != null)
				{
					receiver.Dispose();
				}
			}
			catch (Exception)
			{
			}
			try
			{
				BotMemoryClass memory = this.Memory;
				if (memory != null)
				{
					memory.Dispose();
				}
				BotPersonalStats botPersonalStats = this.BotPersonalStats;
				if (botPersonalStats != null)
				{
					botPersonalStats.Dispose();
				}
			}
			catch (Exception)
			{
			}
			this.PeaceLook = null;
			this.EnemyChooser = null;
			this.Brain = null;
			this.ArtilleryDangerPlace = null;
			this.Mover = null;
			this.SuppressGrenade = null;
			this.AssaultBuildingData = null;
			this.SuppressShoot = null;
			this.BotLay = null;
			this.LoyaltyData = null;
			this.FriendlyTilt = null;
			this.ExternalItemsController = null;
			this.DangerArea = null;
			this.LeaveData = null;
			this.Covers = null;
			this.DebugMemory = null;
			this.SearchData = null;
			this.WarnData = null;
			this.NeutralsCheskData = null;
			this.UnityEditorRunChecker = null;
			this.Medecine = null;
			this.PatrollingData = null;
			this.BotFollower = null;
			this.EatDrinkData = null;
			this.PeaceHardAim = null;
			this.ItemTaker = null;
			this.PatrollingData = null;
			this.HearingSensor = null;
			this.Receiver = null;
			this.GiftData = null;
			this.Exfiltration = null;
		}

		// Token: 0x060085D9 RID: 34265 RVA: 0x0048A494 File Offset: 0x00488694
		public bool IsRole(WildSpawnType role)
		{
			return this.Profile != null && this.Profile.Info != null && this.Profile.Info.Settings != null && this.Profile.Info.Settings.Role == role;
		}

		// Token: 0x060085DA RID: 34266 RVA: 0x001D113C File Offset: 0x001CF33C
		public bool IsFollower()
		{
			return this.Profile != null && this.Profile.Info != null && this.Profile.Info.Settings != null && this.Profile.Info.Settings.IsFollower();
		}

		// Token: 0x060085DB RID: 34267 RVA: 0x0048A4E4 File Offset: 0x004886E4
		public float DistTo(Vector3 v)
		{
			return (this.Transform.position - v).magnitude;
		}

		// Token: 0x060085DC RID: 34268 RVA: 0x0048A50C File Offset: 0x0048870C
		public float SDistTo(Vector3 v)
		{
			return (this.Transform.position - v).sqrMagnitude;
		}

		// Token: 0x060085DD RID: 34269 RVA: 0x001D117C File Offset: 0x001CF37C
		public void method_7(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
		{
			damageInfo.DamageType.IsSelfInflicted();
		}

		// Token: 0x060085DE RID: 34270 RVA: 0x001D118A File Offset: 0x001CF38A
		public bool IsEnemyLookingAtMe(EnemyInfo goalEnemy)
		{
			return goalEnemy != null && this.IsEnemyLookingAtMe(goalEnemy.Person);
		}

		// Token: 0x060085DF RID: 34271 RVA: 0x0048A534 File Offset: 0x00488734
		public bool IsEnemyLookingAtMe(IPlayer gamePerson)
		{
			Vector3 position = this.WeaponRoot.position;
			BifacialTransform weaponRoot = gamePerson.WeaponRoot;
			return GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(position - weaponRoot.position), gamePerson.LookDirection, 0.9659258f);
		}

		// Token: 0x060085E0 RID: 34272 RVA: 0x0048A574 File Offset: 0x00488774
		public void method_8()
		{
			this._lastHitEvent = true;
			this.GetPlayer.OnPlayerDead -= this.method_3;
			this.GetPlayer.BeingHitAction -= this.method_9;
			this.GetPlayer.HealthController.ApplyDamageEvent -= this.method_7;
			this.GetPlayer.HealthController.DiedEvent -= this.method_6;
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.OnBodyBotDead -= this.method_5;
			}
		}

		// Token: 0x060085E1 RID: 34273 RVA: 0x0048A60C File Offset: 0x0048880C
		public void method_9(DamageInfoStruct damageInfo, EBodyPart bodyType, float damageReducedByArmor)
		{
			this.StandBy.GetHit();
			if (damageInfo.Player == null)
			{
				return;
			}
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(damageInfo.Player.iPlayer.ProfileId);
			if (alivePlayerByProfileID != null && !damageInfo.Player.IsAI && damageInfo.Player.iPlayer.Side == EPlayerSide.Savage && !this.Profile.Info.Settings.Role.IsHostileToEverybody() && !alivePlayerByProfileID.Loyalty.CanBeFreeKilled)
			{
				alivePlayerByProfileID.Loyalty.MarkAsCanBeFreeKilled();
			}
			this.BotPersonalStats.GetHit(damageInfo, bodyType);
			this.Memory.GetHit(damageInfo);
			if (damageInfo.Player.iPlayer != null)
			{
				EnemyInfo enemyInfo;
				if (this.EnemiesController.EnemyInfos.TryGetValue(damageInfo.Player.iPlayer, out enemyInfo))
				{
					enemyInfo.LastGetHitTime = Time.time;
				}
				if (damageInfo.Player.iPlayer.Side == this.Side)
				{
					this.BotTalk.TrySay(EPhraseTrigger.FriendlyFire);
				}
			}
		}

		// Token: 0x060085E2 RID: 34274 RVA: 0x0048A71C File Offset: 0x0048891C
		public void method_10()
		{
			try
			{
				this.VoxelesPersonalData.Activate(this.BotsGroup.BotGame.BotsController.CoversData);
				this.LookSensor.Activate();
				this.Settings.Activate();
				this.ExternalItemsController.Activate();
				this.ItemTaker.Activate();
				this.BewarePlantedMine.Activate();
				this.EnemyChooser.Activate();
				this.PlanDropItem.Activate();
				this.MinesData.Activate();
				this.ItemDropper.Activate();
				this.SuppressStationary.Activate();
				this.NavMeshCutterController.Activate();
				this.BotFollower.Activate();
				this.FriendlyTilt.Activate();
				this.RandomPlanItemDropper.Activate();
				this.Tactic.Activate();
				this.EnemiesController.Activate(this.BotsGroup.BotGame.BotsController.OnlineDependenceSettings.CanPersueAxeman);
				this.HearingSensor.Init();
				this.LeaveData.Activate(this.BotsGroup.BotZone.Modifier.LeaveDist);
				this.Receiver.Init();
				this.Mover.Activate();
				this.BotTalk.Activate();
				this.LoyaltyData.Activate();
				this.AssaultDangerArea.Activate();
				this.DangerArea.Activate();
				this.BotPersonalStats.Init(this, this.BotsGroup.BotZone.name);
				this.StandBy.InitPoints(this.BotsGroup.BotZone.Modifier.DistToActivate, this.BotsGroup.BotZone.Modifier.DistToSleep);
				this.method_2();
				this.FlashGrenade.Activate();
				this.PeaceHardAim.Activate();
				this.ShootData.Activate();
				this.PeaceLook.Activate();
				this.NearDoorData.Activate();
				this.AIData.Activate();
				this.UnityEditorRunChecker.Activate();
				this.NightVision.Activate();
				this.SearchData.Activate();
				this.Medecine.Activate();
				this.BotState = EBotState.Active;
				this.Memory.Activate();
				this.SuppressShoot.Activate();
				this.EatDrinkData.Activate();
				this.SecondWeaponData.Activate();
				this.BotLay.Activate();
				this.SuppressGrenade.Activate();
				this.method_11();
				this.Brain.Activate();
				this.PatrollingData.Activate();
				this.WeaponManager.Activate();
				this.BotFollower.TryFindBoss();
				this._activateTime = Time.time;
			}
			catch (Exception)
			{
				this.BotState = EBotState.ActiveFail;
			}
		}

		// Token: 0x060085E3 RID: 34275 RVA: 0x0048A9F4 File Offset: 0x00488BF4
		public void method_11()
		{
			if (this.Settings.FileSettings.Boss.EFFECT_PAINKILLER)
			{
				this.GetPlayer.ActiveHealthController.DoPainKiller();
			}
			if (this.Settings.FileSettings.Boss.DISABLE_METABOLISM)
			{
				this.GetPlayer.HealthController.DisableMetabolism();
			}
			if (this.Settings.FileSettings.Boss.EFFECT_REGENERATION_PER_MIN > 0f)
			{
				this.GetPlayer.ActiveHealthController.DoScavRegeneration(this.Settings.FileSettings.Boss.EFFECT_REGENERATION_PER_MIN);
			}
		}

		// Token: 0x060085E4 RID: 34276 RVA: 0x001D119D File Offset: 0x001CF39D
		public void Disable()
		{
			this.BotState = EBotState.NonActive;
		}

		// Token: 0x060085E5 RID: 34277 RVA: 0x0048AA90 File Offset: 0x00488C90
		public void UpdateManual()
		{
			if (this.BotState == EBotState.Active && this.GetPlayer.HealthController.IsAlive)
			{
				this.StandBy.Update();
				this.LookSensor.ManualUpdate();
				if (this.StandBy.StandByType != BotStandByType.paused)
				{
					if (this._nextGetGoalTime < Time.time)
					{
						this.CalcGoal();
					}
					this.SuppressShoot.ManualUpdate();
					this.HeadData.ManualUpdate();
					this.ShootData.ManualUpdate();
					this.Tilt.ManualUpdate();
					this.NightVision.ManualUpdate();
					this.NearDoorData.Update();
					this.DogFight.ManualUpdate();
					this.FriendChecker.ManualUpdate();
					this.RecoilData.LosingRecoil();
					this.Mover.ManualUpdate();
					this.AimingManager.ManualUpdate();
					this.DoorOpener.ManualUpdate();
					this.Medecine.ManualUpdate();
					this.Boss.ManualUpdate();
					this.BotTalk.ManualUpdate();
					this.WeaponManager.ManualUpdate();
					this.BotRequestController.Update();
					this.GrenadeToPortal.ManualUpdate();
					this.Tactic.UpdateChangeTactics();
					this.Memory.ManualUpdate(Time.deltaTime);
					this.Settings.UpdateManual();
					this.BotRequestController.TryToFind();
					this.WarnData.ManualUpdate();
					this.ArtilleryDangerPlace.ManualUpdate();
					if (this.GetPlayer.UpdateQueue == EUpdateQueue.Update)
					{
						this.Mover.ManualFixedUpdate();
						this.Steering.ManualFixedUpdate();
					}
					this.UnityEditorRunChecker.ManualLateUpdate();
				}
				return;
			}
			if (this.BotState == EBotState.PreActive && this.WeaponManager.IsReady)
			{
				NavMeshHit navMeshHit;
				if (NavMesh.SamplePosition(this.GetPlayer.Position, out navMeshHit, 0.6f, -1))
				{
					this.method_10();
					return;
				}
				if (this._nextTimeCheckBorn < Time.time)
				{
					this._nextTimeCheckBorn = Time.time + 1f;
					this.Transform.position = this.BotsGroup.BotZone.SpawnPoints.RandomElement<ISpawnPoint>().Position + Vector3.up * 0.5f;
					this.method_10();
				}
			}
		}

		// Token: 0x060085E6 RID: 34278 RVA: 0x001D11A6 File Offset: 0x001CF3A6
		public void Deactivate()
		{
			this.BotState = EBotState.NonActive;
		}

		// Token: 0x060085E7 RID: 34279 RVA: 0x001D11AF File Offset: 0x001CF3AF
		public void CalcGoal()
		{
			this._nextGetGoalTime = LocalBotSettingsProviderClass.Core.UPDATE_GOAL_TIMER_SEC + Time.time;
			this.BotsGroup.CalcGoalForBot(this);
		}

		// Token: 0x060085E8 RID: 34280 RVA: 0x001D11D3 File Offset: 0x001CF3D3
		public void FixedUpdate()
		{
			if (this.BotState != EBotState.Active)
			{
				return;
			}
			if (this.GetPlayer.UpdateQueue == EUpdateQueue.FixedUpdate)
			{
				this.Steering.ManualFixedUpdate();
				this.Mover.ManualFixedUpdate();
			}
		}

		// Token: 0x060085E9 RID: 34281 RVA: 0x001D1203 File Offset: 0x001CF403
		public void SetLean(Vector2 lean)
		{
			this.Lean = lean;
		}

		// Token: 0x060085EA RID: 34282 RVA: 0x001D120C File Offset: 0x001CF40C
		public void StopMove()
		{
			this.Mover.Stop();
		}

		// Token: 0x060085EB RID: 34283 RVA: 0x001D1219 File Offset: 0x001CF419
		public void SetTargetMoveSpeed(float speed)
		{
			this.Mover.SetTargetMoveSpeed(speed);
		}

		// Token: 0x060085EC RID: 34284 RVA: 0x001D1227 File Offset: 0x001CF427
		public void MovementResume()
		{
			this.Mover.MovementResume();
		}

		// Token: 0x060085ED RID: 34285 RVA: 0x001D1234 File Offset: 0x001CF434
		public void SetPose(float targetPose)
		{
			this.Mover.SetPose(targetPose);
		}

		// Token: 0x060085EE RID: 34286 RVA: 0x001D1242 File Offset: 0x001CF442
		public void MovementPause(float pauseTime)
		{
			this.Mover.MovementPause(pauseTime, true);
		}

		// Token: 0x060085EF RID: 34287 RVA: 0x001D1251 File Offset: 0x001CF451
		public void SetDieCallback(Action<BotOwner> botDied)
		{
			this._botDiedCallback = botDied;
		}

		// Token: 0x060085F0 RID: 34288 RVA: 0x001D125A File Offset: 0x001CF45A
		public void GoToByWay(Vector3[] way, float reachDist = -1f)
		{
			if (reachDist < 0f)
			{
				reachDist = this.Settings.FileSettings.Move.REACH_DIST;
			}
			this.Mover.GoToByWay(way, reachDist);
		}

		// Token: 0x060085F1 RID: 34289 RVA: 0x001D128A File Offset: 0x001CF48A
		public NavMeshPathStatus GoToPoint(Vector3 position, bool slowAtTheEnd = true, float reachDist = -1f, bool getUpWithCheck = false, bool mustHaveWay = true, bool mustGetUp = true, bool onlyShortTrie = false, bool force = false)
		{
			if (reachDist < 0f)
			{
				reachDist = this.Settings.FileSettings.Move.REACH_DIST;
			}
			return this.Mover.GoToPoint(position, slowAtTheEnd, reachDist, true, mustHaveWay, onlyShortTrie, force);
		}

		// Token: 0x060085F2 RID: 34290 RVA: 0x001D12C2 File Offset: 0x001CF4C2
		public void OnDrawGizmos()
		{
		}

		// Token: 0x060085F3 RID: 34291 RVA: 0x001D12C4 File Offset: 0x001CF4C4
		public void OnDrawGizmosSelected()
		{
			GClass403.DrawBotOwnerGizmosSelected(this);
		}

		// Token: 0x060085F4 RID: 34292 RVA: 0x001D12CC File Offset: 0x001CF4CC
		public void SetHandle(string toString)
		{
		}

		// Token: 0x060085F5 RID: 34293 RVA: 0x001D12CE File Offset: 0x001CF4CE
		public HashSet<Vector3> CarePositions()
		{
			return this.Covers.CarePositions();
		}

		// Token: 0x060085F6 RID: 34294 RVA: 0x001D12DB File Offset: 0x001CF4DB
		public IAnimator GetArmsAnimatorCommon()
		{
			return this.GetPlayer.GetArmsAnimatorCommon();
		}

		// Token: 0x060085F7 RID: 34295 RVA: 0x001D12E8 File Offset: 0x001CF4E8
		public void SetArmsAnimatorCommon(IAnimator animator)
		{
			this.GetPlayer.SetArmsAnimatorCommon(animator);
		}

		// Token: 0x060085F8 RID: 34296 RVA: 0x001D12F6 File Offset: 0x001CF4F6
		public GStruct156<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
		{
			return this.GetPlayer.FindItemById(itemId, checkDistance, checkOwnership);
		}

		// Token: 0x060085F9 RID: 34297 RVA: 0x001D1306 File Offset: 0x001CF506
		public float SqrDistHorizontal(Vector3 trg)
		{
			return GClass855.SqrDistHorizontal(this.Position, trg);
		}

		// Token: 0x060085FA RID: 34298 RVA: 0x001D1314 File Offset: 0x001CF514
		public bool ShouldApplyDamage(Player target, DamageInfoStruct damage, EBodyPart bodyPartType)
		{
			return this.EnemiesController.MissController.ShouldApplyDamage(target, damage, bodyPartType);
		}

		// Token: 0x04006EDD RID: 28381
		public const float DIST_CHECK_NAVMESH = 0.6f;

		// Token: 0x04006EDE RID: 28382
		public static readonly Vector3 STAY_HEIGHT = new Vector3(0f, 1.15f, 0f);

		// Token: 0x04006EDF RID: 28383
		public static readonly Vector3 SIT_HEIGHT = new Vector3(0f, 0.55f, 0f);

		// Token: 0x04006EE0 RID: 28384
		public const string PATH_TO_AI = "AI";

		// Token: 0x04006EE1 RID: 28385
		public const string PATH_TO_AI_DEBUG = "AIDebug";

		// Token: 0x04006EE2 RID: 28386
		public static int BotCount;

		// Token: 0x04006EE3 RID: 28387
		private Action<BotOwner> _botDiedCallback;

		// Token: 0x04006EE4 RID: 28388
		private EBotState _botState;

		// Token: 0x04006EE5 RID: 28389
		private bool _lastHitEvent;

		// Token: 0x04006EE6 RID: 28390
		private float _nextGetGoalTime = 2f;

		// Token: 0x04006EE7 RID: 28391
		private float _preActivateTime;

		// Token: 0x04006EE8 RID: 28392
		private float _activateTime;

		// Token: 0x04006EE9 RID: 28393
		private float _nextTimeCheckBorn;

		// Token: 0x04006EEA RID: 28394
		public GClass410 DecisionProxy;

		// Token: 0x04006EEB RID: 28395
		public GClass402 DebugMemory;

		// Token: 0x04006EEC RID: 28396
		public Transform LookedTransform;

		// Token: 0x04006EED RID: 28397
		public BotMemoryClass Memory;

		// Token: 0x04006EEE RID: 28398
		public BotDifficultySettingsClass Settings;

		// Token: 0x04006EEF RID: 28399
		private bool _isLocalGame;

		// Token: 0x04006EF0 RID: 28400
		public float InertiaonDownSpeedTEMP = 3f;

		// Token: 0x04006EF1 RID: 28401
		public float CollectedAngDownSpeedTEMP = 38f;
	}
}
