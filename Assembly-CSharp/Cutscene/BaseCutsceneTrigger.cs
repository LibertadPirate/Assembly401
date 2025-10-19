using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;
using UnityEngine.Timeline;

namespace Cutscene
{
	// Token: 0x020009FC RID: 2556
	public class BaseCutsceneTrigger : MonoBehaviour
	{
		// Token: 0x140000FD RID: 253
		// (add) Token: 0x0600533E RID: 21310 RVA: 0x003D7D78 File Offset: 0x003D5F78
		// (remove) Token: 0x0600533F RID: 21311 RVA: 0x003D7DB0 File Offset: 0x003D5FB0
		public event Action<BaseCutsceneTrigger, Player> OnPlayerCausesCutscene
		{
			[CompilerGenerated]
			add
			{
				Action<BaseCutsceneTrigger, Player> action = this.action_0;
				Action<BaseCutsceneTrigger, Player> action2;
				do
				{
					action2 = action;
					Action<BaseCutsceneTrigger, Player> value2 = (Action<BaseCutsceneTrigger, Player>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<BaseCutsceneTrigger, Player>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<BaseCutsceneTrigger, Player> action = this.action_0;
				Action<BaseCutsceneTrigger, Player> action2;
				do
				{
					action2 = action;
					Action<BaseCutsceneTrigger, Player> value2 = (Action<BaseCutsceneTrigger, Player>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<BaseCutsceneTrigger, Player>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140000FE RID: 254
		// (add) Token: 0x06005340 RID: 21312 RVA: 0x003D7DE8 File Offset: 0x003D5FE8
		// (remove) Token: 0x06005341 RID: 21313 RVA: 0x003D7E20 File Offset: 0x003D6020
		public event Action<Player> OnCutsceneEnded
		{
			[CompilerGenerated]
			add
			{
				Action<Player> action = this.action_1;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Player> action = this.action_1;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06005342 RID: 21314 RVA: 0x001AF90A File Offset: 0x001ADB0A
		public int CutsceneID
		{
			get
			{
				return this._cutsceneID;
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06005343 RID: 21315 RVA: 0x001AF912 File Offset: 0x001ADB12
		public Vector3 StartPosition
		{
			get
			{
				return this._startPosition;
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06005344 RID: 21316 RVA: 0x001AF91A File Offset: 0x001ADB1A
		public Vector3 StartViewDirection
		{
			get
			{
				return this._startViewDirection;
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06005345 RID: 21317 RVA: 0x001AF922 File Offset: 0x001ADB22
		public float StartPlayerPosLevel
		{
			get
			{
				return this._startPlayerPosLevel;
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06005346 RID: 21318 RVA: 0x001AF92A File Offset: 0x001ADB2A
		public bool NeedToProneAtStart
		{
			get
			{
				return this._needToProneAtStart;
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06005347 RID: 21319 RVA: 0x001AF932 File Offset: 0x001ADB32
		public Vector3 CutsceneEndPlayerPosition
		{
			get
			{
				return this._cutsceneEndPlayerPosition;
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06005348 RID: 21320 RVA: 0x001AF93A File Offset: 0x001ADB3A
		public TimelineAsset TimeLineAsset
		{
			get
			{
				return this._timelineAsset;
			}
		}

		// Token: 0x06005349 RID: 21321 RVA: 0x003D7E58 File Offset: 0x003D6058
		public virtual void Awake()
		{
			GClass1048.Instance.AddActiveCutsceneTrigger(this);
			CutsceneTriggerStartInfoSO.StartPlayerValues playerStartInfo = CutsceneTriggerStartInfoSO.Instance.GetPlayerStartInfo(base.gameObject.scene.name, this._cutsceneID);
			if (playerStartInfo != null)
			{
				this._startPosition = playerStartInfo.startPosition;
				this._startViewDirection = playerStartInfo.startViewDirection;
				this._startPlayerPosLevel = playerStartInfo.startPlayerPosLevel;
				this._needToProneAtStart = playerStartInfo.needToProneAtStart;
				this._cutsceneEndPlayerPosition = playerStartInfo.cutsceneEndPlayerPos;
			}
		}

		// Token: 0x0600534A RID: 21322 RVA: 0x001AF942 File Offset: 0x001ADB42
		public void CallStartCutscene(IPlayer player)
		{
			if (!player.IsYourPlayer)
			{
				return;
			}
			this.player_0 = GamePlayerOwner.MyPlayer;
			Action<BaseCutsceneTrigger, Player> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this, GamePlayerOwner.MyPlayer);
		}

		// Token: 0x0600534B RID: 21323 RVA: 0x003D7ED4 File Offset: 0x003D60D4
		public void CallEndCutscene()
		{
			Action<Player> action = this.action_1;
			if (action != null)
			{
				action(this.player_0);
			}
			this.player_0 = null;
			if (this._callServerTeleportOnEnd)
			{
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3563>().Invoke(base.gameObject.scene.name, this.CutsceneID);
			}
		}

		// Token: 0x040049C7 RID: 18887
		[CompilerGenerated]
		private Action<BaseCutsceneTrigger, Player> action_0;

		// Token: 0x040049C8 RID: 18888
		[CompilerGenerated]
		private Action<Player> action_1;

		// Token: 0x040049C9 RID: 18889
		[GAttribute16]
		[SerializeField]
		private int _cutsceneID = -1;

		// Token: 0x040049CA RID: 18890
		[GAttribute16]
		[SerializeField]
		private Vector3 _startPosition;

		// Token: 0x040049CB RID: 18891
		[GAttribute16]
		[SerializeField]
		private Vector3 _startViewDirection;

		// Token: 0x040049CC RID: 18892
		[GAttribute16]
		[SerializeField]
		private float _startPlayerPosLevel;

		// Token: 0x040049CD RID: 18893
		[GAttribute16]
		[SerializeField]
		private bool _needToProneAtStart;

		// Token: 0x040049CE RID: 18894
		[GAttribute16]
		[SerializeField]
		private Vector3 _cutsceneEndPlayerPosition;

		// Token: 0x040049CF RID: 18895
		public CutsceneFakePlayerSteps fakePlayerSteps;

		// Token: 0x040049D0 RID: 18896
		[SerializeField]
		private TimelineAsset _timelineAsset;

		// Token: 0x040049D1 RID: 18897
		[SerializeField]
		private bool _callServerTeleportOnEnd;

		// Token: 0x040049D2 RID: 18898
		private Player player_0;
	}
}
