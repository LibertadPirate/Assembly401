using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Interactive;
using EFT.UI;
using EFT.UI.BattleTimer;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FE2 RID: 4066
	[GAttribute8(-500)]
	public abstract class AbstractGame : MonoBehaviour, IGame, IDisposable
	{
		// Token: 0x06007DD6 RID: 32214 RVA: 0x0046DFB8 File Offset: 0x0046C1B8
		public static TGame Create<TGame>(EUpdateQueue updateQueue, TimeSpan? sessionTime = null, string goName = "GAME") where TGame : AbstractGame
		{
			TGame tgame = new GameObject(goName).AddComponent<TGame>();
			tgame.GameTimer = new GameTimerClass(sessionTime);
			tgame.UpdateQueue = updateQueue;
			TGame tgame2 = tgame;
			EGameType gameType;
			if (!(tgame is HideoutGame))
			{
				if (!(tgame is LocalGame))
				{
					if (!(tgame is EftNetworkGame))
					{
						if (!(tgame is NarrateGame))
						{
							gameType = tgame.GameType;
						}
						else
						{
							gameType = EGameType.Narrate;
						}
					}
					else
					{
						gameType = EGameType.Online;
					}
				}
				else
				{
					gameType = EGameType.Offline;
				}
			}
			else
			{
				gameType = EGameType.Hideout;
			}
			tgame2.GameType = gameType;
			Action<EGameType> action = AbstractGame.action_0;
			if (action != null)
			{
				action(tgame.GameType);
			}
			tgame.StartCoroutine(tgame.method_0());
			return tgame;
		}

		// Token: 0x06007DD7 RID: 32215 RVA: 0x001CC034 File Offset: 0x001CA234
		public virtual void Dispose()
		{
			this.CompositeDisposable.Dispose();
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}

		// Token: 0x06007DD8 RID: 32216 RVA: 0x001CC04C File Offset: 0x001CA24C
		public IEnumerator method_0()
		{
			AbstractGame.Class1151 @class = new AbstractGame.Class1151(0);
			@class.abstractGame_0 = this;
			return @class;
		}

		// Token: 0x06007DD9 RID: 32217 RVA: 0x001CC05B File Offset: 0x001CA25B
		public virtual void FixedUpdate()
		{
			if (this.bool_0)
			{
				this.bool_0 = false;
				return;
			}
			base.StartCoroutine(this.method_0());
		}

		// Token: 0x06007DDA RID: 32218 RVA: 0x001CC07A File Offset: 0x001CA27A
		public virtual void LateFixedUpdate()
		{
		}

		// Token: 0x06007DDB RID: 32219 RVA: 0x001CC07C File Offset: 0x001CA27C
		public virtual void LateUpdate()
		{
			this.bool_1 = false;
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06007DDC RID: 32220 RVA: 0x001CC085 File Offset: 0x001CA285
		// (set) Token: 0x06007DDD RID: 32221 RVA: 0x001CC08D File Offset: 0x001CA28D
		public GameStatus Status { get; set; }

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06007DDE RID: 32222 RVA: 0x001CC096 File Offset: 0x001CA296
		// (set) Token: 0x06007DDF RID: 32223 RVA: 0x001CC09E File Offset: 0x001CA29E
		public GameTimerClass GameTimer { get; set; }

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06007DE0 RID: 32224 RVA: 0x001CC0A7 File Offset: 0x001CA2A7
		// (set) Token: 0x06007DE1 RID: 32225 RVA: 0x001CC0AF File Offset: 0x001CA2AF
		public EGameType GameType { get; set; }

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06007DE2 RID: 32226 RVA: 0x001CC0B8 File Offset: 0x001CA2B8
		public float PastTime
		{
			get
			{
				if (!this.bool_1)
				{
					this.float_0 = this.GameTimer.PastTimeSeconds();
					this.bool_1 = true;
				}
				return this.float_0;
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06007DE3 RID: 32227 RVA: 0x001CC0E0 File Offset: 0x001CA2E0
		// (set) Token: 0x06007DE4 RID: 32228 RVA: 0x001CC0E8 File Offset: 0x001CA2E8
		public EUpdateQueue UpdateQueue { get; set; }

		// Token: 0x140001AA RID: 426
		// (add) Token: 0x06007DE5 RID: 32229 RVA: 0x0046E080 File Offset: 0x0046C280
		// (remove) Token: 0x06007DE6 RID: 32230 RVA: 0x0046E0B4 File Offset: 0x0046C2B4
		public static event Action<EGameType> OnGameTypeSetted
		{
			[CompilerGenerated]
			add
			{
				Action<EGameType> action = AbstractGame.action_0;
				Action<EGameType> action2;
				do
				{
					action2 = action;
					Action<EGameType> value2 = (Action<EGameType>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EGameType>>(ref AbstractGame.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EGameType> action = AbstractGame.action_0;
				Action<EGameType> action2;
				do
				{
					action2 = action;
					Action<EGameType> value2 = (Action<EGameType>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EGameType>>(ref AbstractGame.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06007DE7 RID: 32231 RVA: 0x001CC0F1 File Offset: 0x001CA2F1
		// (set) Token: 0x06007DE8 RID: 32232 RVA: 0x0046E0E8 File Offset: 0x0046C2E8
		public float FixedDeltaTime
		{
			get
			{
				return Time.fixedDeltaTime;
			}
			set
			{
				if (value <= 0.05f)
				{
					Time.fixedDeltaTime = value;
					Debug.LogFormat("Fixed DT = {0}", new object[]
					{
						this.FixedDeltaTime
					});
					return;
				}
				Debug.LogErrorFormat("Attemption to set to low fixed dt '{0}'", new object[]
				{
					value
				});
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06007DE9 RID: 32233 RVA: 0x001CC0F8 File Offset: 0x001CA2F8
		public virtual float LastServerTimeStamp
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06007DEA RID: 32234 RVA: 0x001CC0FF File Offset: 0x001CA2FF
		public virtual int LastServerFrameId
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06007DEB RID: 32235
		public abstract string LocationObjectId { get; }

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06007DEC RID: 32236 RVA: 0x001CC102 File Offset: 0x001CA302
		public bool InRaid
		{
			get
			{
				return this is Interface13 || this is LocalGame;
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06007DED RID: 32237
		public abstract GameUI GameUi { get; }

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06007DEE RID: 32238
		public abstract string ProfileId { get; }

		// Token: 0x140001AB RID: 427
		// (add) Token: 0x06007DEF RID: 32239 RVA: 0x0046E13C File Offset: 0x0046C33C
		// (remove) Token: 0x06007DF0 RID: 32240 RVA: 0x0046E174 File Offset: 0x0046C374
		public event Action<string, float?> OnMatchingStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, float?> action = this.action_1;
				Action<string, float?> action2;
				do
				{
					action2 = action;
					Action<string, float?> value2 = (Action<string, float?>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, float?>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, float?> action = this.action_1;
				Action<string, float?> action2;
				do
				{
					action2 = action;
					Action<string, float?> value2 = (Action<string, float?>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, float?>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06007DF1 RID: 32241 RVA: 0x0046E1AC File Offset: 0x0046C3AC
		public void ShowNewSecretExit(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
		{
			if (prevStatus == EExfiltrationStatus.Hidden)
			{
				point.OnStatusChanged -= this.ShowNewSecretExit;
				this.GameUi.TimerPanel.SwitchTimers(point.Settings.Name, true);
				this.GameUi.TimerPanel.ShowTimer(true, false);
			}
		}

		// Token: 0x06007DF2 RID: 32242 RVA: 0x0046E200 File Offset: 0x0046C400
		public void UpdateExfiltrationUi(ExfiltrationPoint point, bool contains, bool initial = false)
		{
			ExitTriggerSettings settings = point.Settings;
			bool flag = false;
			if (contains)
			{
				flag = point.HasMetRequirements(this.ProfileId);
			}
			float num = (point.Status == EExfiltrationStatus.Countdown) ? (settings.ExfiltrationTime - ((point.ExfiltrationStartTime > 0f) ? (this.PastTime - point.ExfiltrationStartTime) : 0f)) : (flag ? settings.ExfiltrationTime : (-this.PastTime));
			if (contains && point.Status != EExfiltrationStatus.NotPresent)
			{
				if (settings.PlayersCount > 0)
				{
					this.GameUi.BattleUiPmcCount.Show(settings.PlayersCount, point.QueuedPlayers.Count);
				}
				if (flag)
				{
					this.GameUi.BattleUiPanelExitTrigger.Show(num);
				}
				else
				{
					this.GameUi.BattleUiPanelExitTrigger.Close();
				}
			}
			this.GameUi.TimerPanel.UpdateExfiltrationTimers(point, flag, contains, initial, num, point.Status);
			this.GameUi.TimerPanel.SetMainTimerState(point.Settings.Name, flag ? EMainTimerState.StayInEpInside : EMainTimerState.FindEp);
		}

		// Token: 0x06007DF3 RID: 32243 RVA: 0x0046E308 File Offset: 0x0046C508
		public void OnEpInteraction(ExfiltrationPoint point, bool entered)
		{
			ExitTriggerSettings settings = point.Settings;
			bool flag = point.QueuedPlayers.Contains(this.ProfileId);
			if (entered)
			{
				this.UpdateExfiltrationUi(point, point.Entered.Any(new Func<Player, bool>(this.method_1)), false);
				this.GameUi.TimerPanel.SwitchTimers(point.Settings.Name, true);
				return;
			}
			this.GameUi.BattleUiPmcCount.Close();
			this.GameUi.BattleUiPanelExitTrigger.Close();
			if (flag)
			{
				this.GameUi.TimerPanel.ShowTimer(true, false);
			}
			if (string.IsNullOrEmpty(settings.Name))
			{
				return;
			}
			if (point.Status == EExfiltrationStatus.RegularMode)
			{
				this.GameUi.TimerPanel.UpdateExfiltrationTimers(point, true, point.Entered.Any(new Func<Player, bool>(this.method_2)), false, settings.MaxTime * 60f - this.PastTime, point.Status);
			}
			this.GameUi.TimerPanel.SetMainTimerState(point.Settings.Name, flag ? EMainTimerState.StayInEpOutside : EMainTimerState.FindEp);
		}

		// Token: 0x06007DF4 RID: 32244 RVA: 0x001CC117 File Offset: 0x001CA317
		public virtual void SetMatchmakerStatus(string status, float? progress = null)
		{
		}

		// Token: 0x06007DF5 RID: 32245 RVA: 0x001CC119 File Offset: 0x001CA319
		public void InvokeMatchingStatusChanged(string status, float? progress = null)
		{
			Action<string, float?> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(status, progress);
		}

		// Token: 0x06007DF6 RID: 32246 RVA: 0x001CC12D File Offset: 0x001CA32D
		public AbstractGame()
		{
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06007DF7 RID: 32247 RVA: 0x001CC152 File Offset: 0x001CA352
		public GameObject gameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x06007DF8 RID: 32248 RVA: 0x001CC15A File Offset: 0x001CA35A
		[CompilerGenerated]
		public bool method_1(Player x)
		{
			return x.ProfileId == this.ProfileId;
		}

		// Token: 0x06007DF9 RID: 32249 RVA: 0x001CC16D File Offset: 0x001CA36D
		[CompilerGenerated]
		public bool method_2(Player x)
		{
			return x.ProfileId == this.ProfileId;
		}

		// Token: 0x04006ABA RID: 27322
		protected const string HALLOWEEN_PREFAB_PATH = "Prefabs/HALLOWEEN_CONTROLLER";

		// Token: 0x04006ABB RID: 27323
		private bool bool_0 = true;

		// Token: 0x04006ABC RID: 27324
		private readonly WaitForFixedUpdate waitForFixedUpdate_0 = new WaitForFixedUpdate();

		// Token: 0x04006ABD RID: 27325
		protected readonly CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

		// Token: 0x04006ABE RID: 27326
		[CompilerGenerated]
		private GameStatus gameStatus_0;

		// Token: 0x04006ABF RID: 27327
		[CompilerGenerated]
		private GameTimerClass gameTimerClass;

		// Token: 0x04006AC0 RID: 27328
		[CompilerGenerated]
		private EGameType egameType_0;

		// Token: 0x04006AC1 RID: 27329
		private float float_0;

		// Token: 0x04006AC2 RID: 27330
		private bool bool_1;

		// Token: 0x04006AC3 RID: 27331
		[CompilerGenerated]
		private EUpdateQueue eupdateQueue_0;

		// Token: 0x04006AC4 RID: 27332
		[CompilerGenerated]
		private static Action<EGameType> action_0;

		// Token: 0x04006AC5 RID: 27333
		public const float MAX_FIXED_DELTA_TIME = 0.05f;

		// Token: 0x04006AC6 RID: 27334
		[CompilerGenerated]
		private Action<string, float?> action_1;
	}
}
