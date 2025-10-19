using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000503 RID: 1283
public class ChristmasTreePoI : AIPlaceInfoLogic
{
	// Token: 0x17000733 RID: 1843
	// (get) Token: 0x06002A67 RID: 10855 RVA: 0x00192D4A File Offset: 0x00190F4A
	// (set) Token: 0x06002A68 RID: 10856 RVA: 0x00192D52 File Offset: 0x00190F52
	public int ConnectionGroupId { get; set; } = -1;

	// Token: 0x17000734 RID: 1844
	// (get) Token: 0x06002A69 RID: 10857 RVA: 0x00192D5B File Offset: 0x00190F5B
	public KhorovodState KhorovodState_0
	{
		get
		{
			return this._khorovodStates[this._currentStateIndex % this._khorovodStates.Count];
		}
	}

	// Token: 0x17000735 RID: 1845
	// (get) Token: 0x06002A6A RID: 10858 RVA: 0x00192D7A File Offset: 0x00190F7A
	public EInteraction Gesture
	{
		get
		{
			if (!this.RandomGesture)
			{
				return this.KhorovodState_0.Gesture;
			}
			return (EInteraction)GClass856.Random(0f, 8f);
		}
	}

	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x06002A6B RID: 10859 RVA: 0x00192DA0 File Offset: 0x00190FA0
	public EPhraseTrigger Phrase
	{
		get
		{
			if (!this.RandomPhrase)
			{
				return this.KhorovodState_0.Phrase;
			}
			return this._allPhrases[UnityEngine.Random.Range(0, this._allPhrases.Count)];
		}
	}

	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x06002A6C RID: 10860 RVA: 0x00192DD2 File Offset: 0x00190FD2
	public bool HaveGesture
	{
		get
		{
			return this.KhorovodState_0.HaveGesture;
		}
	}

	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x06002A6D RID: 10861 RVA: 0x00192DDF File Offset: 0x00190FDF
	public bool RandomGesture
	{
		get
		{
			return this.KhorovodState_0.RandomGesture;
		}
	}

	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x06002A6E RID: 10862 RVA: 0x00192DEC File Offset: 0x00190FEC
	public bool RandomPhrase
	{
		get
		{
			return this.KhorovodState_0.RandomPhrase;
		}
	}

	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x06002A6F RID: 10863 RVA: 0x00192DF9 File Offset: 0x00190FF9
	public bool ForcedAutomaticFireMode
	{
		get
		{
			return this.KhorovodState_0.ForcedAutomaticFireMode;
		}
	}

	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x06002A70 RID: 10864 RVA: 0x00192E06 File Offset: 0x00191006
	public float Single_0
	{
		get
		{
			return this.KhorovodState_0.RotationVelocity;
		}
	}

	// Token: 0x1700073C RID: 1852
	// (get) Token: 0x06002A71 RID: 10865 RVA: 0x00192E13 File Offset: 0x00191013
	public float Single_1
	{
		get
		{
			return this.KhorovodState_0.Radius;
		}
	}

	// Token: 0x1700073D RID: 1853
	// (get) Token: 0x06002A72 RID: 10866 RVA: 0x00192E20 File Offset: 0x00191020
	public float Single_2
	{
		get
		{
			return this.KhorovodState_0.BotsVelocity;
		}
	}

	// Token: 0x1700073E RID: 1854
	// (get) Token: 0x06002A73 RID: 10867 RVA: 0x00192E2D File Offset: 0x0019102D
	public float Single_3
	{
		get
		{
			return this.KhorovodState_0.LookHeight;
		}
	}

	// Token: 0x1700073F RID: 1855
	// (get) Token: 0x06002A74 RID: 10868 RVA: 0x00192E3A File Offset: 0x0019103A
	public float LookDirectionDelta
	{
		get
		{
			return this._lookDirectionDelta;
		}
	}

	// Token: 0x06002A75 RID: 10869 RVA: 0x00192E42 File Offset: 0x00191042
	public void method_0()
	{
		if (this.skips > this.skipRateRolled)
		{
			this.skips = 0;
			this.skipRateRolled = UnityEngine.Random.Range(this.skipRateMin, this.skipRateMax);
		}
	}

	// Token: 0x06002A76 RID: 10870 RVA: 0x00320708 File Offset: 0x0031E908
	public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
	{
		Vector3 position = aiPlaceInfo.transform.position;
		GroupPoint closest = botsController.CoversData.GetClosest(position);
		if (closest != null)
		{
			this.ConnectionGroupId = closest.ConnectionGroup;
		}
		this.method_0();
		this.skips = this.skipRateRolled / 2;
		bool flag = GClass856.Random(0f, 100f) < botsController.EventsController.KhorovodEvent.Config.Chance;
		base.gameObject.SetActive(flag);
		base.enabled = flag;
		if (flag)
		{
			Array values = Enum.GetValues(typeof(EPhraseTrigger));
			for (int i = 0; i < values.Length; i++)
			{
				this._allPhrases.Add((EPhraseTrigger)values.GetValue(i));
			}
			Singleton<BotEventHandler>.Instance.OnKill += this.ResetEnemiesIgnoreState;
		}
	}

	// Token: 0x06002A77 RID: 10871 RVA: 0x003207E4 File Offset: 0x0031E9E4
	public bool HavePhrase(BotOwner owner)
	{
		if (!this.KhorovodState_0.HavePhrase)
		{
			return false;
		}
		foreach (KhorovodPosition khorovodPosition in this.points)
		{
			if (khorovodPosition.attachedOwner == owner)
			{
				return khorovodPosition.havePhrase;
			}
		}
		return false;
	}

	// Token: 0x06002A78 RID: 10872 RVA: 0x0032085C File Offset: 0x0031EA5C
	public void FixedUpdate()
	{
		this._timeFromStartKhorovodState += Time.fixedDeltaTime;
		this._time += Time.fixedDeltaTime * this.Single_0 / (6.2831855f * this.Single_1);
		if (this._timeFromStartKhorovodState > this.KhorovodState_0.StateDuration)
		{
			do
			{
				this._currentStateIndex = (this._currentStateIndex + 1) % this._khorovodStates.Count;
				if (this._currentStateIndex % this._khorovodStates.Count == 0)
				{
					this.skips++;
					this.method_0();
				}
				this._timeFromStartKhorovodState = 0f;
				if (!this.KhorovodState_0.skip)
				{
					break;
				}
			}
			while (this.skips != this.skipRateRolled);
		}
		if (Time.time > this._prevShootingSwitchIndexTime + this.shootingTime)
		{
			this._prevShootingSwitchIndexTime = Time.time;
			if (this.points.Count > 0)
			{
				this._shootingIndex = (this._shootingIndex + 1) % this.points.Count;
				return;
			}
			this._shootingIndex = 0;
		}
	}

	// Token: 0x06002A79 RID: 10873 RVA: 0x00320974 File Offset: 0x0031EB74
	public int method_1(BotOwner owner)
	{
		for (int i = 0; i < this.points.Count; i++)
		{
			if (this.points[i].attachedOwner == owner)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06002A7A RID: 10874 RVA: 0x003209B4 File Offset: 0x0031EBB4
	public bool Shooting(BotOwner owner)
	{
		int num = this.method_1(owner);
		switch (this.shootersLimit)
		{
		case 1:
			return this.KhorovodState_0.Shooting && num == this._shootingIndex;
		case 2:
			return this.KhorovodState_0.Shooting && (num == this._shootingIndex || (num + 3) % this.points.Count == this._shootingIndex);
		case 3:
			return this.KhorovodState_0.Shooting && (num == this._shootingIndex || (num + 2) % this.points.Count == this._shootingIndex || (num + 4) % this.points.Count == this._shootingIndex);
		default:
			return this.KhorovodState_0.Shooting && num == this._shootingIndex;
		}
	}

	// Token: 0x06002A7B RID: 10875 RVA: 0x00320A90 File Offset: 0x0031EC90
	public void method_2()
	{
		foreach (BotOwner botOwner in this.BotsInKhorovod(true))
		{
			if (botOwner.BewareGrenade.ShallRunAway())
			{
				this.ResetEnemiesIgnoreState(botOwner.BewareGrenade.GrenadeDangerPoint.Grenade.Player.iPlayer);
			}
		}
	}

	// Token: 0x06002A7C RID: 10876 RVA: 0x00320B08 File Offset: 0x0031ED08
	public bool ProcessKhorovodPlace(BotOwner owner)
	{
		this.method_4();
		if (this.points.Count < 6)
		{
			return true;
		}
		using (List<KhorovodPosition>.Enumerator enumerator = this.points.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.attachedOwner == owner)
				{
					return true;
				}
			}
		}
		return this.points.Count < 6;
	}

	// Token: 0x06002A7D RID: 10877 RVA: 0x00192E70 File Offset: 0x00191070
	public Vector3 InitialPosition()
	{
		return base.transform.position + new Vector3(Mathf.Cos(0f), 0f, Mathf.Sin(0f)) * this.Single_1;
	}

	// Token: 0x06002A7E RID: 10878 RVA: 0x00320B8C File Offset: 0x0031ED8C
	public Vector3 GetPoint(BotOwner owner)
	{
		this.method_4();
		bool flag = false;
		KhorovodPosition khorovodPosition = null;
		for (int i = 0; i < this.points.Count; i++)
		{
			KhorovodPosition khorovodPosition2 = this.points[i];
			if (khorovodPosition2.attachedOwner == null || khorovodPosition2.attachedOwner.IsDead)
			{
				khorovodPosition2.attachedOwner = owner;
			}
			if (khorovodPosition2.attachedOwner == owner)
			{
				khorovodPosition = khorovodPosition2;
				flag = true;
				IL_63:
				if (!flag)
				{
					khorovodPosition = new KhorovodPosition();
					khorovodPosition.attachedOwner = owner;
					this.points.Add(khorovodPosition);
				}
				this.method_5();
				if (Time.time > this._nextGrenadeCheck)
				{
					this._nextGrenadeCheck = Time.time + 3f;
					this.method_2();
				}
				if (Time.time > this._prevPhraseRecalcTime)
				{
					this._prevPhraseRecalcTime = Time.time + this._phrasesRecalcPeriod;
					this.method_3();
				}
				return base.transform.position + khorovodPosition.CalcPosition(this.Single_1, this._time);
			}
		}
		goto IL_63;
	}

	// Token: 0x06002A7F RID: 10879 RVA: 0x00320C8C File Offset: 0x0031EE8C
	public void method_3()
	{
		foreach (KhorovodPosition khorovodPosition in this.points)
		{
			khorovodPosition.havePhrase = false;
		}
		int count = this.points.Count;
		int num = Mathf.Min(this.KhorovodState_0.speakersLimit, count);
		int i = 0;
		IL_A5:
		while (i < num)
		{
			int num2 = UnityEngine.Random.Range(0, count);
			for (int j = num2; j < num2 + count; j++)
			{
				if (!this.points[j % count].havePhrase)
				{
					this.points[j % count].havePhrase = true;
					IL_A1:
					i++;
					goto IL_A5;
				}
			}
			goto IL_A1;
		}
	}

	// Token: 0x06002A80 RID: 10880 RVA: 0x00192EAB File Offset: 0x001910AB
	public float GetMoveVelocity()
	{
		return this.Single_2;
	}

	// Token: 0x06002A81 RID: 10881 RVA: 0x00192EB3 File Offset: 0x001910B3
	public Vector3 GetLookPoint()
	{
		return base.transform.position + Vector3.up * this.Single_3;
	}

	// Token: 0x06002A82 RID: 10882 RVA: 0x00320D54 File Offset: 0x0031EF54
	public void method_4()
	{
		for (int i = 0; i < this.points.Count; i++)
		{
			KhorovodPosition khorovodPosition = this.points[i];
			if (khorovodPosition.attachedOwner == null || khorovodPosition.attachedOwner.IsDead)
			{
				this.points.RemoveAt(i);
				i--;
				this.method_5();
			}
		}
	}

	// Token: 0x06002A83 RID: 10883 RVA: 0x00320DB8 File Offset: 0x0031EFB8
	public void method_5()
	{
		for (int i = 0; i < this.points.Count; i++)
		{
			this.points[i].angle = 6.2831855f / (float)this.points.Count * (float)i;
		}
	}

	// Token: 0x06002A84 RID: 10884 RVA: 0x00192ED5 File Offset: 0x001910D5
	public void ResetEnemiesIgnoreState(IPlayer player, IPlayer target)
	{
		if (this.IsNear(target) || this.method_6())
		{
			this.ResetEnemiesIgnoreState(player);
		}
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x00320E04 File Offset: 0x0031F004
	public bool method_6()
	{
		int num = 0;
		int num2 = 0;
		foreach (BotOwner botOwner in this.BotsInKhorovod(true))
		{
			if (botOwner.Brain != null)
			{
				if (botOwner.Brain.BaseBrain.IsLayerActive<GClass73>())
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		return num2 > num;
	}

	// Token: 0x06002A86 RID: 10886 RVA: 0x00320E78 File Offset: 0x0031F078
	public void ResetEnemiesIgnoreState(IPlayer player)
	{
		if (player != null && !player.IsAI)
		{
			foreach (BotOwner botOwner in this.BotsInKhorovod(false))
			{
				if (!(botOwner == null) && !botOwner.IsDead && botOwner.BotsGroup != null && botOwner.EnemiesController != null && botOwner.EnemiesController.EnemyInfos != null)
				{
					botOwner.BotsGroup.AddEnemy(player, EBotEnemyCause.christmas);
					EnemyInfo enemyInfo;
					if (botOwner.EnemiesController.EnemyInfos.TryGetValue(player, out enemyInfo))
					{
						enemyInfo.SetIgnoreState(false);
					}
				}
			}
			return;
		}
	}

	// Token: 0x06002A87 RID: 10887 RVA: 0x00320F2C File Offset: 0x0031F12C
	public bool IsNear(IPlayer player)
	{
		return player != null && this.KhorovodState_0 != null && player.Position.SqrDistance(base.transform.position) < this.KhorovodState_0.Radius * this.KhorovodState_0.Radius * 4f;
	}

	// Token: 0x06002A88 RID: 10888 RVA: 0x00192EEF File Offset: 0x001910EF
	public IEnumerable<BotOwner> BotsInKhorovod(bool nearOnly = true)
	{
		ChristmasTreePoI.Class296 @class = new ChristmasTreePoI.Class296(-2);
		@class.christmasTreePoI_0 = this;
		@class.bool_1 = nearOnly;
		return @class;
	}

	// Token: 0x06002A89 RID: 10889 RVA: 0x00192F06 File Offset: 0x00191106
	public void OnDestroy()
	{
		if (Singleton<BotEventHandler>.Instance != null)
		{
			Singleton<BotEventHandler>.Instance.OnKill -= this.ResetEnemiesIgnoreState;
		}
	}

	// Token: 0x06002A8A RID: 10890 RVA: 0x00320F7C File Offset: 0x0031F17C
	public void OnDrawGizmosSelected()
	{
		float radius = 0f;
		if (this.KhorovodState_0 != null)
		{
			radius = this.Single_1;
		}
		GClass810.DrawCircle(base.transform.position, Vector3.up, Color.green, radius);
		this.method_5();
		foreach (KhorovodPosition khorovodPosition in this.points)
		{
			Gizmos.DrawSphere(base.transform.position + khorovodPosition.CalcPosition(radius, this._time), 0.25f);
		}
	}

	// Token: 0x040021D0 RID: 8656
	private const float GRENADE_CHECK_PERIOD = 3f;

	// Token: 0x040021D1 RID: 8657
	private const int KHOROVOD_BOTS_LIMIT = 6;

	// Token: 0x040021D2 RID: 8658
	[SerializeField]
	private List<KhorovodPosition> points = new List<KhorovodPosition>();

	// Token: 0x040021D3 RID: 8659
	[SerializeField]
	private List<KhorovodState> _khorovodStates = new List<KhorovodState>();

	// Token: 0x040021D5 RID: 8661
	private int _currentStateIndex;

	// Token: 0x040021D6 RID: 8662
	private float _time;

	// Token: 0x040021D7 RID: 8663
	private float _timeFromStartKhorovodState;

	// Token: 0x040021D8 RID: 8664
	private float _nextGrenadeCheck;

	// Token: 0x040021D9 RID: 8665
	private List<EPhraseTrigger> _allPhrases = new List<EPhraseTrigger>();

	// Token: 0x040021DA RID: 8666
	[SerializeField]
	[Range(0f, 1f)]
	private float _lookDirectionDelta = 0.2f;

	// Token: 0x040021DB RID: 8667
	[SerializeField]
	private float _phrasesRecalcPeriod = 1.2f;

	// Token: 0x040021DC RID: 8668
	private int _shootingIndex;

	// Token: 0x040021DD RID: 8669
	private float _prevPhraseRecalcTime;

	// Token: 0x040021DE RID: 8670
	private float _prevShootingSwitchIndexTime;

	// Token: 0x040021DF RID: 8671
	public float shootingTime = 0.6f;

	// Token: 0x040021E0 RID: 8672
	[Range(1f, 3f)]
	public int shootersLimit = 1;

	// Token: 0x040021E1 RID: 8673
	public int skipRateMin = 10;

	// Token: 0x040021E2 RID: 8674
	public int skipRateMax = 16;

	// Token: 0x040021E3 RID: 8675
	public int skips = 9999;

	// Token: 0x040021E4 RID: 8676
	public int skipRateRolled;
}
