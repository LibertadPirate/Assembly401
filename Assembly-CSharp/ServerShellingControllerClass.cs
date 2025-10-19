using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts.ArtilleryShelling;
using EFT;
using EFT.GlobalEvents;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200051A RID: 1306
public class ServerShellingControllerClass : IDisposable
{
	// Token: 0x1700074E RID: 1870
	// (get) Token: 0x06002AEC RID: 10988 RVA: 0x001933D4 File Offset: 0x001915D4
	public ArtilleryShellingMapConfiguration CurrentMapConfiguration
	{
		get
		{
			return this.ArtilleryShellingMapConfiguration_0;
		}
	}

	// Token: 0x1700074F RID: 1871
	// (get) Token: 0x06002AED RID: 10989 RVA: 0x001933DC File Offset: 0x001915DC
	// (set) Token: 0x06002AEE RID: 10990 RVA: 0x001933E4 File Offset: 0x001915E4
	public bool ShellingOn { get; set; }

	// Token: 0x17000750 RID: 1872
	// (get) Token: 0x06002AEF RID: 10991 RVA: 0x001933ED File Offset: 0x001915ED
	// (set) Token: 0x06002AF0 RID: 10992 RVA: 0x001933F5 File Offset: 0x001915F5
	public bool TargetShellingOn { get; set; }

	// Token: 0x17000751 RID: 1873
	// (get) Token: 0x06002AF1 RID: 10993 RVA: 0x001933FE File Offset: 0x001915FE
	// (set) Token: 0x06002AF2 RID: 10994 RVA: 0x00193406 File Offset: 0x00191606
	public bool PauseOn { get; set; }

	// Token: 0x17000752 RID: 1874
	// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x0019340F File Offset: 0x0019160F
	public static ServerShellingControllerClass Instance
	{
		get
		{
			if (!(Singleton<GameWorld>.Instance == null))
			{
				return Singleton<GameWorld>.Instance.ServerShellingController;
			}
			return null;
		}
	}

	// Token: 0x06002AF4 RID: 10996 RVA: 0x00321EF8 File Offset: 0x003200F8
	public ServerShellingControllerClass()
	{
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x06002AF5 RID: 10997 RVA: 0x00321FC0 File Offset: 0x003201C0
	public Task method_0(CancellationToken cancellationToken)
	{
		ServerShellingControllerClass.Struct17 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ServerShellingControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ServerShellingControllerClass.Struct17>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002AF6 RID: 10998 RVA: 0x0019342A File Offset: 0x0019162A
	public void method_1()
	{
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3553>(new Action<GClass3553>(this.method_4)));
	}

	// Token: 0x06002AF7 RID: 10999 RVA: 0x00322004 File Offset: 0x00320204
	public void method_2()
	{
		GameWorld instance = Singleton<GameWorld>.Instance;
		if (instance == null)
		{
			return;
		}
		foreach (Player player in instance.AllAlivePlayersList)
		{
			Vector3 position;
			if (!(player == null) && player.AbstractQuestControllerClass != null && player.IsYourPlayer && this.method_3(player, out position))
			{
				bool flag;
				string text;
				this.PositionInShellingZoneCheck(position, out flag, out text);
				if (flag)
				{
					AbstractQuestControllerClass gclass4004_ = player.AbstractQuestControllerClass;
					if (gclass4004_ != null)
					{
						gclass4004_.CheckUnderArtillery();
					}
				}
			}
		}
	}

	// Token: 0x06002AF8 RID: 11000 RVA: 0x003220A8 File Offset: 0x003202A8
	public bool method_3(IPlayer player, out Vector3 position)
	{
		position = default(Vector3);
		if (player == null)
		{
			return false;
		}
		if (!player.HealthController.IsAlive)
		{
			return false;
		}
		if (player.PlayerBones == null)
		{
			return false;
		}
		if (player.PlayerBones.BodyTransform == null)
		{
			return false;
		}
		position = player.Position;
		return true;
	}

	// Token: 0x06002AF9 RID: 11001 RVA: 0x003220FC File Offset: 0x003202FC
	public void method_4(GClass3553 flareSuccessEvent)
	{
		if (!flareSuccessEvent.AmmoTemplate.ContainsType(FlareEventType.CallArtilleryOnMyself))
		{
			return;
		}
		if (flareSuccessEvent.FiredPlayer.PlayerBones == null)
		{
			return;
		}
		if (this.Dictionary_0.Count + this.Dictionary_1.Count >= this.ArtilleryShellingGlobalSettings_0.MaxCalledShellingCount)
		{
			NotifyEvent notifyEvent = GlobalEventHandlerClass.CreateEvent<NotifyEvent>();
			notifyEvent.MessageType = NotifyEvent.EMessageType.ArtilleryBusy;
			notifyEvent.ReceiverId = flareSuccessEvent.FiredPlayer.Id;
			notifyEvent.Invoke();
			return;
		}
		Vector3 position = flareSuccessEvent.FiredPlayer.Transform.position;
		this.StartShellingPosition(position);
	}

	// Token: 0x06002AFA RID: 11002 RVA: 0x00193458 File Offset: 0x00191658
	public void method_5()
	{
	}

	// Token: 0x06002AFB RID: 11003 RVA: 0x0019345A File Offset: 0x0019165A
	public void method_6()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x06002AFC RID: 11004 RVA: 0x0032218C File Offset: 0x0032038C
	public void OnUpdate()
	{
		if (this.ShellingOn && !this.PauseOn)
		{
			this.method_10();
		}
		this.method_11();
		this.method_35();
		if (this.Bool_3)
		{
			this.method_9();
		}
		this.method_34();
		if (this.ActiveProjectiles.Count == 0)
		{
			this.method_7();
		}
	}

	// Token: 0x06002AFD RID: 11005 RVA: 0x00193474 File Offset: 0x00191674
	public void method_7()
	{
		if (!this.ShellingOn && this.Bool_5)
		{
			this.method_15();
		}
		if (!this.TargetShellingOn && this.Dictionary_1.Count == 0)
		{
			this.method_16();
		}
	}

	// Token: 0x06002AFE RID: 11006 RVA: 0x003221E4 File Offset: 0x003203E4
	public void StartShellingPosition(Vector3 position)
	{
		ArtilleryShellingZone zone = this.ArtilleryShellingMapConfiguration_0.ShellingZones.FirstOrDefault(new Func<ArtilleryShellingZone, bool>(ServerShellingControllerClass.Class299.class299_0.method_0));
		if (zone.Equals(null))
		{
			return;
		}
		zone.ID = zone.ID + "_" + UnityEngine.Random.Range(0, int.MaxValue).ToString();
		zone.Center = position;
		this.method_25(ref zone);
		this.StartEventShelling(zone, this.ArtilleryShellingMapConfiguration_0.InitCalledShellingTime).HandleExceptions();
	}

	// Token: 0x06002AFF RID: 11007 RVA: 0x00322280 File Offset: 0x00320480
	public void StartImmediateShellingZone(string zoneId)
	{
		ServerShellingControllerClass.Class300 @class = new ServerShellingControllerClass.Class300();
		@class.zoneId = zoneId;
		bool flag = false;
		foreach (KeyValuePair<ArtilleryShellingZone, GClass645> keyValuePair in this.Dictionary_1)
		{
			if (keyValuePair.Key.ID == @class.zoneId)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			ArtilleryShellingZone zone = this.ArtilleryShellingMapConfiguration_0.ShellingZones.First(new Func<ArtilleryShellingZone, bool>(@class.method_0));
			this.StartEventShelling(zone, this.ArtilleryShellingMapConfiguration_0.InitShellingTimer).HandleExceptions();
		}
	}

	// Token: 0x06002B00 RID: 11008 RVA: 0x00322330 File Offset: 0x00320530
	public Task method_8(float secondsDelay)
	{
		ServerShellingControllerClass.Struct20 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ServerShellingControllerClass = this;
		@struct.secondsDelay = secondsDelay;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ServerShellingControllerClass.Struct20>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B01 RID: 11009 RVA: 0x0032237C File Offset: 0x0032057C
	public Task StartEventShelling(ArtilleryShellingZone zone, float initShellingTime)
	{
		ServerShellingControllerClass.Struct19 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ServerShellingControllerClass = this;
		@struct.zone = zone;
		@struct.initShellingTime = initShellingTime;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ServerShellingControllerClass.Struct19>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B02 RID: 11010 RVA: 0x003223D0 File Offset: 0x003205D0
	public void StopShelling()
	{
		foreach (GClass644 gclass in this.Dictionary_0.Values)
		{
			foreach (int item in gclass.PlayersInAlertZone.Keys)
			{
				this.HashSet_0.Add(item);
			}
			gclass.RefreshProcess();
		}
		this.ShellingOn = false;
	}

	// Token: 0x06002B03 RID: 11011 RVA: 0x001934A7 File Offset: 0x001916A7
	public void SetPauseState(bool pauseOn)
	{
		this.PauseOn = pauseOn;
	}

	// Token: 0x06002B04 RID: 11012 RVA: 0x00322480 File Offset: 0x00320680
	public void method_9()
	{
		ClientShellingControllerClass clientShellingController = Singleton<GameWorld>.Instance.ClientShellingController;
		for (int i = 0; i < this.ActiveProjectiles.Count; i++)
		{
			ArtilleryServerProjectileClass byIndex = this.ActiveProjectiles.GetByIndex(i);
			int id = byIndex.id;
			if (!clientShellingController.ActiveClientProjectiles.ContainsKey(id))
			{
				clientShellingController.CreateActiveProjectile(id, byIndex.startPosition);
			}
			else
			{
				this.ArtilleryPacketStruct.id = id;
				this.ArtilleryPacketStruct.position = byIndex.currentPosition;
				this.ArtilleryPacketStruct.explosion = byIndex.explosion;
				clientShellingController.ActiveClientProjectiles[id].SyncProjectileState(ref this.ArtilleryPacketStruct);
			}
		}
	}

	// Token: 0x06002B05 RID: 11013 RVA: 0x00322528 File Offset: 0x00320728
	public void method_10()
	{
		if (this.Int_2 == this.ArtilleryShellingMapConfiguration_0.ShellingCount)
		{
			return;
		}
		this.Bool_5 = true;
		foreach (ArtilleryShellingZone artilleryShellingZone in this.Dictionary_0.Keys)
		{
			GClass644 gclass = this.Dictionary_0[artilleryShellingZone];
			if (gclass.roundsCountCurrent != gclass.roundsCountTarget)
			{
				this.Bool_5 = false;
				if (gclass.pauseBetweenRoundOn)
				{
					gclass.CalculateRoundsPause();
					this.Bool_5 = false;
				}
				else if (gclass.pauseBetweenShotOn)
				{
					gclass.CalculateShotsPause();
				}
				else if (gclass.shotsCountCurrent == gclass.shotsCountTarget)
				{
					float time = UnityEngine.Random.Range(artilleryShellingZone.PauseBetweenRounds.x, artilleryShellingZone.PauseBetweenRounds.y);
					gclass.InitRoundsPause(time);
				}
				else
				{
					this.method_18(artilleryShellingZone, gclass);
					float time2 = UnityEngine.Random.Range(artilleryShellingZone.PauseBetweenShots.x, artilleryShellingZone.PauseBetweenShots.y);
					gclass.InitShotPause(time2);
				}
			}
		}
		if (this.Bool_4)
		{
			this.List_2.Clear();
			foreach (KeyValuePair<ArtilleryShellingZone, GClass644> keyValuePair in this.Dictionary_0)
			{
				this.List_2.Add(new ValueTuple<ArtilleryShellingZone, GClass644>(keyValuePair.Key, keyValuePair.Value));
			}
			foreach (KeyValuePair<ArtilleryShellingZone, GClass645> keyValuePair2 in this.Dictionary_1)
			{
				this.List_2.Add(new ValueTuple<ArtilleryShellingZone, GClass644>(keyValuePair2.Key, keyValuePair2.Value));
			}
			this.method_13(this.List_2);
			this.Bool_4 = false;
		}
		if (this.Bool_5)
		{
			this.StopShelling();
			this.Int_2++;
			if (this.Int_2 != this.ArtilleryShellingMapConfiguration_0.ShellingCount)
			{
				this.method_8(UnityEngine.Random.Range(this.ArtilleryShellingMapConfiguration_0.PauseBetweenShellings.x, this.ArtilleryShellingMapConfiguration_0.PauseBetweenShellings.y)).HandleExceptions();
			}
		}
	}

	// Token: 0x06002B06 RID: 11014 RVA: 0x0032278C File Offset: 0x0032098C
	public void method_11()
	{
		if (this.Dictionary_1.Count == 0)
		{
			return;
		}
		List<ArtilleryShellingZone> list = new List<ArtilleryShellingZone>();
		foreach (ArtilleryShellingZone artilleryShellingZone in this.Dictionary_1.Keys)
		{
			GClass645 gclass = this.Dictionary_1[artilleryShellingZone];
			if (gclass.roundsCountCurrent == gclass.roundsCountTarget)
			{
				list.Add(artilleryShellingZone);
			}
			else if (gclass.pauseBetweenRoundOn)
			{
				gclass.CalculateRoundsPause();
			}
			else if (gclass.pauseBetweenShotOn)
			{
				gclass.CalculateShotsPause();
			}
			else
			{
				if (gclass.shotsCountCurrent == gclass.shotsCountTarget)
				{
					float time = UnityEngine.Random.Range(artilleryShellingZone.PauseBetweenRounds.x, artilleryShellingZone.PauseBetweenRounds.y);
					gclass.InitRoundsPause(time);
				}
				else
				{
					this.method_18(artilleryShellingZone, gclass);
					float time2 = UnityEngine.Random.Range(artilleryShellingZone.PauseBetweenShots.x, artilleryShellingZone.PauseBetweenShots.y);
					gclass.InitShotPause(time2);
				}
				if (this.Bool_4)
				{
					this.List_2.Clear();
					foreach (KeyValuePair<ArtilleryShellingZone, GClass644> keyValuePair in this.Dictionary_0)
					{
						this.List_2.Add(new ValueTuple<ArtilleryShellingZone, GClass644>(keyValuePair.Key, keyValuePair.Value));
					}
					foreach (KeyValuePair<ArtilleryShellingZone, GClass645> keyValuePair2 in this.Dictionary_1)
					{
						this.List_2.Add(new ValueTuple<ArtilleryShellingZone, GClass644>(keyValuePair2.Key, keyValuePair2.Value));
					}
					this.method_13(this.List_2);
					this.Bool_4 = false;
				}
			}
		}
		foreach (ArtilleryShellingZone key in list)
		{
			GClass645 gclass2;
			if (this.Dictionary_1.TryGetValue(key, out gclass2))
			{
				foreach (int item in gclass2.PlayersInAlertZone.Keys)
				{
					this.HashSet_1.Add(item);
				}
				this.Dictionary_1.Remove(key);
			}
		}
		if (this.TargetShellingOn && this.Dictionary_1.Count == 0)
		{
			this.TargetShellingOn = false;
		}
		list.Clear();
	}

	// Token: 0x06002B07 RID: 11015 RVA: 0x00322A94 File Offset: 0x00320C94
	public bool method_12(Player player)
	{
		foreach (CompoundItem thisItem in player.InventoryController.Inventory.Equipment.GetCollections(ServerShellingControllerClass.Ienumerable_0))
		{
			using (IEnumerator<Item> enumerator2 = thisItem.GetNotMergedItems().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.TemplateId == this.MongoID_0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06002B08 RID: 11016 RVA: 0x00322B3C File Offset: 0x00320D3C
	public void method_13(List<ValueTuple<ArtilleryShellingZone, GClass644>> zonesAndProcesses)
	{
		foreach (Player player in this.GameWorld_0.AllAlivePlayersList)
		{
			bool flag = this.method_12(player);
			int playerId = player.PlayerId;
			if (flag && player.HealthController.IsAlive)
			{
				bool flag2 = false;
				Vector3 position = player.Position;
				ValueTuple<ArtilleryShellingZone, GClass644, Vector3, float> valueTuple = default(ValueTuple<ArtilleryShellingZone, GClass644, Vector3, float>);
				foreach (ValueTuple<ArtilleryShellingZone, GClass644> valueTuple2 in zonesAndProcesses)
				{
					ArtilleryShellingZone item = valueTuple2.Item1;
					GClass644 item2 = valueTuple2.Item2;
					for (int i = 0; i < item2.ShellingPoints.Count; i++)
					{
						position.y = item2.ShellingPoints[i].y;
						float num = item2.ShellingPoints[i].SqrDistance(position);
						if (num <= valueTuple.Item4 || valueTuple.Equals(default(ValueTuple<ArtilleryShellingZone, GClass644, Vector3, float>)))
						{
							valueTuple = new ValueTuple<ArtilleryShellingZone, GClass644, Vector3, float>(item, item2, item2.ShellingPoints[i], num);
						}
					}
				}
				if (valueTuple.Equals(default(ValueTuple<ArtilleryShellingZone, GClass644, Vector3, float>)))
				{
					this.method_14(zonesAndProcesses, playerId);
				}
				else
				{
					GStruct150[] alarmStages = valueTuple.Item1.AlarmStages;
					float x = alarmStages[alarmStages.Length - 1].Value.x;
					if (Mathf.Sqrt(valueTuple.Item4) < x)
					{
						flag2 = true;
					}
					if (flag2 && (this.ShellingOn || this.TargetShellingOn))
					{
						if (!valueTuple.Item2.PlayersInAlertZone.ContainsKey(playerId))
						{
							valueTuple.Item2.PlayersInAlertZone.Add(playerId, new GClass642());
						}
						GClass642 gclass = valueTuple.Item2.PlayersInAlertZone[playerId];
						gclass.point = valueTuple.Item3;
						gclass.zoneId = valueTuple.Item1.ID;
						this.method_17(playerId, gclass.zoneId, gclass.point);
					}
					else
					{
						this.method_14(zonesAndProcesses, playerId);
					}
				}
			}
			else
			{
				this.method_14(zonesAndProcesses, playerId);
			}
		}
	}

	// Token: 0x06002B09 RID: 11017 RVA: 0x00322DA8 File Offset: 0x00320FA8
	public void method_14(List<ValueTuple<ArtilleryShellingZone, GClass644>> zonesAndProcesses, int playerID)
	{
		foreach (ValueTuple<ArtilleryShellingZone, GClass644> valueTuple in zonesAndProcesses)
		{
			valueTuple.Item2.PlayersInAlertZone.Remove(playerID);
		}
		this.method_17(playerID, "", Vector3.zero);
	}

	// Token: 0x06002B0A RID: 11018 RVA: 0x00322E14 File Offset: 0x00321014
	public void method_15()
	{
		foreach (int playerId in this.HashSet_0)
		{
			this.method_17(playerId, "", Vector3.zero);
		}
		this.HashSet_0.Clear();
		this.Bool_5 = false;
	}

	// Token: 0x06002B0B RID: 11019 RVA: 0x00322E84 File Offset: 0x00321084
	public void method_16()
	{
		if (this.HashSet_1.Count == 0)
		{
			return;
		}
		foreach (int playerId in this.HashSet_1)
		{
			this.method_17(playerId, "", Vector3.zero);
		}
		this.HashSet_1.Clear();
	}

	// Token: 0x06002B0C RID: 11020 RVA: 0x001934B0 File Offset: 0x001916B0
	public void method_17(int playerId, string zoneId, Vector3 nearestPoint)
	{
		GlobalEventHandlerClass.CreateEvent<ChangePlayerShellingAlertStateEvent>().Invoke(playerId, zoneId, nearestPoint);
	}

	// Token: 0x06002B0D RID: 11021 RVA: 0x00322EFC File Offset: 0x003210FC
	public void method_18(ArtilleryShellingZone zone, GClass644 process)
	{
		ServerShellingControllerClass.Class301 @class = new ServerShellingControllerClass.Class301();
		@class.process = process;
		ArtilleryBrigade artilleryBrigade = this.ArtilleryShellingMapConfiguration_0.Brigades.First(new Func<ArtilleryBrigade, bool>(@class.method_0));
		int num = UnityEngine.Random.Range(0, artilleryBrigade.ArtilleryGuns.Length - 1);
		ArtilleryGun artilleryGun = artilleryBrigade.ArtilleryGuns[num];
		ArtilleryServerProjectileClass projectile = this.Gclass1507_0.GetProjectile();
		int index = UnityEngine.Random.Range(0, @class.process.ShellingPoints.Count);
		Vector3 a = @class.process.ShellingPoints[index];
		Vector2 vector = zone.PointRadius * UnityEngine.Random.insideUnitCircle;
		Vector3 shellingZonePoint = a + new Vector3(vector.x, 0f, vector.y);
		Vector3 zero = Vector3.zero;
		this.method_26(shellingZonePoint, out zero);
		this.RegisterArtilleryProjectile(projectile);
		this.ActiveProjectiles.Add(projectile.id, projectile);
		bool firstInShellingZone = @class.process.shotsCountCurrent == 0 && @class.process.roundsCountCurrent == 0;
		bool lastInShellingZone = @class.process.shotsCountCurrent == @class.process.shotsCountTarget - 1 && @class.process.roundsCountCurrent == @class.process.roundsCountTarget - 1;
		bool firstInRound = @class.process.shotsCountCurrent == 0;
		bool lastInRound = @class.process.shotsCountCurrent == @class.process.shotsCountTarget - 1;
		projectile.InitFly(artilleryGun.Position, zero, zone.ExplosionDistanceRange, zone.ID, firstInShellingZone, lastInShellingZone, firstInRound, lastInRound);
		GlobalEventHandlerClass.CreateEvent<InitShellingProjectileFlyEvent>().Invoke(projectile.id, projectile.speed, projectile.startPosition, projectile.finalPosition);
	}

	// Token: 0x06002B0E RID: 11022 RVA: 0x003230B4 File Offset: 0x003212B4
	public List<Vector3> method_19(ArtilleryShellingZone zone)
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		List<Vector3> list = zone.PointsWorldPositions.ToList<Vector3>();
		int num = UnityEngine.Random.Range((int)zone.PointsInShellings.x, (int)zone.PointsInShellings.y);
		if (num > zone.PointsWorldPositions.Length)
		{
			num = zone.PointsWorldPositions.Length;
		}
		if (num < 0)
		{
			num = 0;
		}
		list = list.Shuffle<Vector3>();
		list.RemoveRange(num, list.Count - num);
		return list;
	}

	// Token: 0x06002B0F RID: 11023 RVA: 0x00323130 File Offset: 0x00321330
	public ArtilleryBrigade method_20(ArtilleryShellingZone shellingZone)
	{
		ArtilleryBrigade[] brigades = this.ArtilleryShellingMapConfiguration_0.Brigades;
		float num = 10000f;
		ArtilleryBrigade result = default(ArtilleryBrigade);
		foreach (ArtilleryBrigade artilleryBrigade in brigades)
		{
			float num2 = Vector3.Distance(shellingZone.Center, artilleryBrigade.ArtilleryGuns[1].Position);
			if (num2 < num)
			{
				num = num2;
				result = artilleryBrigade;
			}
		}
		return result;
	}

	// Token: 0x06002B10 RID: 11024 RVA: 0x00323198 File Offset: 0x00321398
	public void method_21(int zonesToGet, ref List<ArtilleryShellingZone> buffer)
	{
		buffer.Clear();
		List<ArtilleryShellingZone> list = this.method_22().ToList<ArtilleryShellingZone>().Shuffle<ArtilleryShellingZone>();
		int num = 0;
		while (num < zonesToGet && num < list.Count)
		{
			buffer.Add(list[num]);
			num++;
		}
	}

	// Token: 0x06002B11 RID: 11025 RVA: 0x001934BF File Offset: 0x001916BF
	public IEnumerable<ArtilleryShellingZone> method_22()
	{
		ServerShellingControllerClass.Class303 @class = new ServerShellingControllerClass.Class303(-2);
		@class.ServerShellingControllerClass = this;
		return @class;
	}

	// Token: 0x06002B12 RID: 11026 RVA: 0x001934CF File Offset: 0x001916CF
	public void method_23(int capacity)
	{
		this.Gclass1507_0 = new GClass1507();
		this.Gclass1507_0.InitPool(capacity, this.ArtilleryShellingGlobalSettings_0);
	}

	// Token: 0x06002B13 RID: 11027 RVA: 0x003231E0 File Offset: 0x003213E0
	public void method_24()
	{
		for (int i = 0; i < this.ArtilleryShellingMapConfiguration_0.ShellingZones.Length; i++)
		{
			ArtilleryShellingZone artilleryShellingZone = this.ArtilleryShellingMapConfiguration_0.ShellingZones[i];
			this.method_25(ref artilleryShellingZone);
			this.ArtilleryShellingMapConfiguration_0.ShellingZones[i] = artilleryShellingZone;
		}
	}

	// Token: 0x06002B14 RID: 11028 RVA: 0x00323234 File Offset: 0x00321434
	public void method_25(ref ArtilleryShellingZone zone)
	{
		float num = zone.GridStep.x * zone.Points.x;
		float num2 = zone.GridStep.y * zone.Points.y;
		Vector3 s = new Vector3(num, 0.01f, num2);
		zone.ZoneBounds = new List<Vector2>();
		Vector2[] array = new Vector2[4];
		List<Vector3> list = new List<Vector3>();
		Matrix4x4 lhs = Matrix4x4.TRS(zone.Center, Quaternion.Euler(0f, zone.Rotate, 0f), s);
		int num3 = 0;
		while ((float)num3 < zone.Points.y)
		{
			float num4 = -(num2 / 2f + zone.GridStep.y / 2f) + zone.GridStep.y * (float)(num3 + 1);
			int num5 = 0;
			while ((float)num5 < zone.Points.x)
			{
				float num6 = -(num / 2f + zone.GridStep.x / 2f) + zone.GridStep.x * (float)(num5 + 1);
				Vector3 pos = new Vector3(num6 / num, 0f, num4 / num2);
				Vector3 s2 = new Vector3(zone.PointRadius, 0.01f, zone.PointRadius);
				Matrix4x4 rhs = Matrix4x4.TRS(pos, Quaternion.identity, s2);
				Matrix4x4 matrix = lhs * rhs;
				Vector3 vector = this.method_32(matrix);
				list.Add(vector);
				if (num3 == 0 && num5 == 0)
				{
					array[0] = new Vector2(vector.x, vector.z);
				}
				if (num3 == 0 && (float)num5 == zone.Points.x - 1f)
				{
					array[1] = new Vector2(vector.x, vector.z);
				}
				if ((float)num3 == zone.Points.y - 1f && num5 == 0)
				{
					array[3] = new Vector2(vector.x, vector.z);
				}
				if ((float)num3 == zone.Points.y - 1f && (float)num5 == zone.Points.x - 1f)
				{
					array[2] = new Vector2(vector.x, vector.z);
				}
				num5++;
			}
			num3++;
		}
		zone.ZoneBounds = array.ToList<Vector2>();
		zone.PointsWorldPositions = list.ToArray();
	}

	// Token: 0x06002B15 RID: 11029 RVA: 0x00323498 File Offset: 0x00321698
	public bool method_26(Vector3 shellingZonePoint, out Vector3 geometryPoint)
	{
		shellingZonePoint.y = 300f;
		RaycastHit raycastHit = default(RaycastHit);
		if (Physics.Raycast(shellingZonePoint, Vector3.down, out raycastHit, 400f, EFTHardSettings.Instance.MOVEMENT_MASK))
		{
			geometryPoint = raycastHit.point;
			return true;
		}
		geometryPoint = Vector3.zero;
		return false;
	}

	// Token: 0x06002B16 RID: 11030 RVA: 0x003234F8 File Offset: 0x003216F8
	public void RegisterArtilleryProjectile(ArtilleryServerProjectileClass serverProjectile)
	{
		ArtilleryPacketStruct netPacket = serverProjectile.GetNetPacket();
		serverProjectile.ExplosionEvent += this.method_28;
		this.GameWorld_0.ArtilleryProjectilesStates.Add(netPacket);
	}

	// Token: 0x06002B17 RID: 11031 RVA: 0x001934EE File Offset: 0x001916EE
	public void method_27(ArtilleryServerProjectileClass serverProjectile)
	{
		serverProjectile.ExplosionEvent -= this.method_28;
	}

	// Token: 0x06002B18 RID: 11032 RVA: 0x00323530 File Offset: 0x00321730
	public void method_28(ArtilleryServerProjectileClass serverProjectile)
	{
		try
		{
			serverProjectile.explosion = true;
			if (this.Bool_3)
			{
				this.method_30(serverProjectile);
			}
			else
			{
				this.method_31(serverProjectile);
			}
			this.method_27(serverProjectile);
			this.method_29(serverProjectile);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		serverProjectile.Deactivate();
		this.Gclass1507_0.ReturnProjectile(serverProjectile);
		this.ActiveProjectiles.Remove(serverProjectile.id);
	}

	// Token: 0x06002B19 RID: 11033 RVA: 0x003235A8 File Offset: 0x003217A8
	public void method_29(ArtilleryServerProjectileClass serverProjectile)
	{
		ServerShellingControllerClass.Class302 @class = new ServerShellingControllerClass.Class302();
		@class.serverProjectile = serverProjectile;
		ArtilleryShellingZone artilleryShellingZone = default(ArtilleryShellingZone);
		if (this.Dictionary_0.Keys.Any(new Func<ArtilleryShellingZone, bool>(@class.method_0)))
		{
			artilleryShellingZone = this.Dictionary_0.First(new Func<KeyValuePair<ArtilleryShellingZone, GClass644>, bool>(@class.method_1)).Key;
		}
		else if (this.Dictionary_1.Keys.Any(new Func<ArtilleryShellingZone, bool>(@class.method_2)))
		{
			artilleryShellingZone = this.Dictionary_1.First(new Func<KeyValuePair<ArtilleryShellingZone, GClass645>, bool>(@class.method_3)).Key;
		}
		float maxLenghtZoneSide = this.method_36(artilleryShellingZone);
		float radius = this.method_37(maxLenghtZoneSide);
		GlobalEventHandlerClass.CreateEvent<ShellingProjectileExplosionEvent>().Invoke(@class.serverProjectile.zoneID, radius, artilleryShellingZone.Center);
		if (@class.serverProjectile.firstInRoundForZone)
		{
			GlobalEventHandlerClass.CreateEvent<FirstShellingExplosionInRoundEvent>().Invoke(@class.serverProjectile.zoneID, radius, artilleryShellingZone.Center);
			this.method_2();
		}
		if (@class.serverProjectile.lastInRoundForZone)
		{
			GlobalEventHandlerClass.CreateEvent<LastShellingExplosionInRoundEvent>().Invoke(@class.serverProjectile.zoneID, radius, artilleryShellingZone.Center);
			this.method_2();
		}
		if (@class.serverProjectile.firstInShellingForZone)
		{
			GlobalEventHandlerClass.CreateEvent<FirstShellingExplosionZoneEvent>().Invoke(@class.serverProjectile.zoneID, radius, artilleryShellingZone.Center);
			this.method_2();
		}
		if (@class.serverProjectile.lastInShellingForZone)
		{
			GlobalEventHandlerClass.CreateEvent<LastShellingExplosionZoneEvent>().Invoke(@class.serverProjectile.zoneID, radius, artilleryShellingZone.Center);
			this.method_2();
		}
	}

	// Token: 0x06002B1A RID: 11034 RVA: 0x00323734 File Offset: 0x00321934
	public void method_30(ArtilleryServerProjectileClass serverProjectile)
	{
		this.ArtilleryPacketStruct.position = serverProjectile.currentPosition;
		this.ArtilleryPacketStruct.explosion = true;
		Singleton<GameWorld>.Instance.ClientShellingController.ActiveClientProjectiles[serverProjectile.id].SyncProjectileState(ref this.ArtilleryPacketStruct);
	}

	// Token: 0x06002B1B RID: 11035 RVA: 0x00323784 File Offset: 0x00321984
	public void method_31(ArtilleryServerProjectileClass projectileServer)
	{
		ArtilleryPacketStruct netPacket = projectileServer.GetNetPacket();
		netPacket.explosion = true;
		this.GameWorld_0.ArtilleryProjectilesStates.Add(netPacket);
	}

	// Token: 0x06002B1C RID: 11036 RVA: 0x003237B4 File Offset: 0x003219B4
	public Vector3 method_32(Matrix4x4 matrix)
	{
		Vector3 result;
		result.x = matrix.m03;
		result.y = matrix.m13;
		result.z = matrix.m23;
		return result;
	}

	// Token: 0x06002B1D RID: 11037 RVA: 0x003237EC File Offset: 0x003219EC
	public Task InitAirdrop(int time, Vector3 position)
	{
		ServerShellingControllerClass.Struct18 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ServerShellingControllerClass = this;
		@struct.time = time;
		@struct.position = position;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ServerShellingControllerClass.Struct18>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002B1E RID: 11038 RVA: 0x00193502 File Offset: 0x00191702
	public void method_33(string zoneID)
	{
		this.Queue_0.Enqueue(zoneID);
	}

	// Token: 0x06002B1F RID: 11039 RVA: 0x00323840 File Offset: 0x00321A40
	public void method_34()
	{
		if (this.Queue_0.Count == 0)
		{
			return;
		}
		List<Player> allAlivePlayersList = this.GameWorld_0.AllAlivePlayersList;
		this.List_3.Clear();
		foreach (Player player in allAlivePlayersList)
		{
			if (this.method_12(player))
			{
				this.List_3.Add(player.PlayerId);
			}
		}
		GlobalEventHandlerClass.CreateEvent<ShellingNotifyEvent>().Invoke(this.List_3.ToArray(), this.Queue_0.Dequeue());
	}

	// Token: 0x06002B20 RID: 11040 RVA: 0x00193510 File Offset: 0x00191710
	public void method_35()
	{
		this.Float_4 += Time.fixedDeltaTime;
		if (this.Float_4 < this.Float_3)
		{
			return;
		}
		this.Float_4 = 0f;
		this.Bool_4 = true;
	}

	// Token: 0x06002B21 RID: 11041 RVA: 0x003238E8 File Offset: 0x00321AE8
	public float method_36(ArtilleryShellingZone zone)
	{
		float maxLenghtZoneSide = (zone.Points.x >= zone.Points.y) ? (zone.Points.x * zone.GridStep.x) : (zone.Points.y * zone.GridStep.y);
		return this.method_37(maxLenghtZoneSide);
	}

	// Token: 0x06002B22 RID: 11042 RVA: 0x00193545 File Offset: 0x00191745
	public float method_37(float maxLenghtZoneSide)
	{
		return maxLenghtZoneSide / Mathf.Sqrt(2f);
	}

	// Token: 0x06002B23 RID: 11043 RVA: 0x00193553 File Offset: 0x00191753
	public void Dispose()
	{
		this.method_6();
	}

	// Token: 0x06002B24 RID: 11044 RVA: 0x0032394C File Offset: 0x00321B4C
	public void PositionInShellingZoneCheck(Vector3 position, out bool inShellingPos, out string zoneID)
	{
		inShellingPos = false;
		zoneID = "";
		foreach (ArtilleryShellingZone artilleryShellingZone in this.Dictionary_0.Keys)
		{
			inShellingPos = this.method_38(position, artilleryShellingZone.ZoneBounds, artilleryShellingZone.Center);
			if (inShellingPos)
			{
				zoneID = artilleryShellingZone.ID;
				return;
			}
		}
		foreach (ArtilleryShellingZone artilleryShellingZone2 in this.Dictionary_1.Keys)
		{
			inShellingPos = this.method_38(position, artilleryShellingZone2.ZoneBounds, artilleryShellingZone2.Center);
			if (inShellingPos)
			{
				zoneID = artilleryShellingZone2.ID;
				break;
			}
		}
	}

	// Token: 0x06002B25 RID: 11045 RVA: 0x00323A30 File Offset: 0x00321C30
	public bool method_38(Vector3 p, List<Vector2> bounds, Vector3 center)
	{
		Vector3 vector = new Vector3(bounds[0].x, p.y, bounds[0].y);
		Vector3 vector2 = new Vector3(bounds[1].x, p.y, bounds[1].y);
		Vector3 vector3 = new Vector3(bounds[2].x, p.y, bounds[2].y);
		Vector3 vector4 = new Vector3(bounds[3].x, p.y, bounds[3].y);
		Vector3 vector5 = p - vector;
		Vector3 vector6 = p - vector2;
		Vector3 vector7 = p - vector3;
		Vector3 vector8 = p - vector4;
		Vector3 vector9 = vector4 - vector;
		Vector3 vector10 = vector - vector2;
		Vector3 vector11 = vector2 - vector3;
		Vector3 vector12 = vector3 - vector4;
		float num = Vector3.Dot(vector5.normalized, vector9.normalized);
		float num2 = Vector3.Dot(vector6.normalized, vector10.normalized);
		float num3 = Vector3.Dot(vector7.normalized, vector11.normalized);
		float num4 = Vector3.Dot(vector8.normalized, vector12.normalized);
		return num > 0f && num2 > 0f && num3 > 0f && num4 > 0f;
	}

	// Token: 0x04002236 RID: 8758
	[NonSerialized]
	public BackendConfigSettingsClass.ArtilleryShellingGlobalSettings ArtilleryShellingGlobalSettings_0;

	// Token: 0x04002237 RID: 8759
	[NonSerialized]
	public ArtilleryShellingMapConfiguration ArtilleryShellingMapConfiguration_0;

	// Token: 0x04002238 RID: 8760
	[NonSerialized]
	public List<ArtilleryBrigade> List_0;

	// Token: 0x04002239 RID: 8761
	[NonSerialized]
	public ArtilleryBrigade ArtilleryBrigade_0;

	// Token: 0x0400223A RID: 8762
	[NonSerialized]
	public Dictionary<ArtilleryShellingZone, GClass644> Dictionary_0 = new Dictionary<ArtilleryShellingZone, GClass644>();

	// Token: 0x0400223B RID: 8763
	[NonSerialized]
	public Dictionary<ArtilleryShellingZone, GClass645> Dictionary_1 = new Dictionary<ArtilleryShellingZone, GClass645>();

	// Token: 0x0400223C RID: 8764
	[NonSerialized]
	public List<ArtilleryShellingZone> List_1 = new List<ArtilleryShellingZone>();

	// Token: 0x0400223D RID: 8765
	[NonSerialized]
	public List<ValueTuple<ArtilleryShellingZone, GClass644>> List_2 = new List<ValueTuple<ArtilleryShellingZone, GClass644>>();

	// Token: 0x0400223E RID: 8766
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400223F RID: 8767
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002240 RID: 8768
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04002241 RID: 8769
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04002242 RID: 8770
	[NonSerialized]
	public GameWorld GameWorld_0;

	// Token: 0x04002243 RID: 8771
	[NonSerialized]
	public GClass1507 Gclass1507_0;

	// Token: 0x04002244 RID: 8772
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x04002245 RID: 8773
	public GClass818<int, ArtilleryServerProjectileClass> ActiveProjectiles = new GClass818<int, ArtilleryServerProjectileClass>(0);

	// Token: 0x04002246 RID: 8774
	[NonSerialized]
	public const float Float_0 = 300f;

	// Token: 0x04002247 RID: 8775
	[NonSerialized]
	public const float Float_1 = 400f;

	// Token: 0x04002248 RID: 8776
	[NonSerialized]
	public float Float_2;

	// Token: 0x04002249 RID: 8777
	[NonSerialized]
	public int Int_1 = 60;

	// Token: 0x0400224A RID: 8778
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400224B RID: 8779
	[NonSerialized]
	public float Float_3 = 3f;

	// Token: 0x0400224C RID: 8780
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400224D RID: 8781
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400224E RID: 8782
	[NonSerialized]
	public List<int> List_3 = new List<int>();

	// Token: 0x0400224F RID: 8783
	[NonSerialized]
	public Queue<string> Queue_0 = new Queue<string>();

	// Token: 0x04002250 RID: 8784
	[NonSerialized]
	public int Int_2;

	// Token: 0x04002251 RID: 8785
	[NonSerialized]
	public float Float_5;

	// Token: 0x04002252 RID: 8786
	[NonSerialized]
	public float Float_6;

	// Token: 0x04002253 RID: 8787
	[NonSerialized]
	public float Float_7;

	// Token: 0x04002254 RID: 8788
	[NonSerialized]
	public float Float_8;

	// Token: 0x04002255 RID: 8789
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

	// Token: 0x04002256 RID: 8790
	[NonSerialized]
	public CancellationToken CancellationToken_0;

	// Token: 0x04002257 RID: 8791
	[NonSerialized]
	public List<ArtilleryPacketStruct> List_4 = new List<ArtilleryPacketStruct>();

	// Token: 0x04002258 RID: 8792
	[NonSerialized]
	public ArtilleryPacketStruct ArtilleryPacketStruct;

	// Token: 0x04002259 RID: 8793
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400225A RID: 8794
	[NonSerialized]
	public MongoID MongoID_0 = new MongoID("6655e35b6bc645cb7b059912");

	// Token: 0x0400225B RID: 8795
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400225C RID: 8796
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x0400225D RID: 8797
	[NonSerialized]
	public HashSet<int> HashSet_1 = new HashSet<int>();

	// Token: 0x0400225E RID: 8798
	[NonSerialized]
	public static IEnumerable<EquipmentSlot> Ienumerable_0 = new EquipmentSlot[]
	{
		EquipmentSlot.ArmorVest,
		EquipmentSlot.Pockets
	};

	// Token: 0x020022F6 RID: 8950
	[CompilerGenerated]
	[Serializable]
	public class Class299
	{
		// Token: 0x06010F9E RID: 69534 RVA: 0x00230AD1 File Offset: 0x0022ECD1
		public bool method_0(ArtilleryShellingZone x)
		{
			return x.UseInCalledShelling;
		}

		// Token: 0x0400D225 RID: 53797
		public static readonly ServerShellingControllerClass.Class299 class299_0 = new ServerShellingControllerClass.Class299();

		// Token: 0x0400D226 RID: 53798
		public static Func<ArtilleryShellingZone, bool> func_0;
	}

	// Token: 0x020022F7 RID: 8951
	[CompilerGenerated]
	public class Class300
	{
		// Token: 0x06010FA0 RID: 69536 RVA: 0x00230AE1 File Offset: 0x0022ECE1
		public bool method_0(ArtilleryShellingZone x)
		{
			return x.ID == this.zoneId;
		}

		// Token: 0x0400D227 RID: 53799
		public string zoneId;
	}

	// Token: 0x020022F8 RID: 8952
	[CompilerGenerated]
	public class Class301
	{
		// Token: 0x06010FA2 RID: 69538 RVA: 0x00230AFC File Offset: 0x0022ECFC
		public bool method_0(ArtilleryBrigade x)
		{
			return x.ID == this.process.shellingBrigadeID;
		}

		// Token: 0x0400D228 RID: 53800
		public GClass644 process;
	}

	// Token: 0x020022F9 RID: 8953
	[CompilerGenerated]
	public class Class302
	{
		// Token: 0x06010FA4 RID: 69540 RVA: 0x00230B19 File Offset: 0x0022ED19
		public bool method_0(ArtilleryShellingZone x)
		{
			return x.ID == this.serverProjectile.zoneID;
		}

		// Token: 0x06010FA5 RID: 69541 RVA: 0x00230B31 File Offset: 0x0022ED31
		public bool method_1(KeyValuePair<ArtilleryShellingZone, GClass644> x)
		{
			return x.Key.ID == this.serverProjectile.zoneID;
		}

		// Token: 0x06010FA6 RID: 69542 RVA: 0x00230B4F File Offset: 0x0022ED4F
		public bool method_2(ArtilleryShellingZone x)
		{
			return x.ID == this.serverProjectile.zoneID;
		}

		// Token: 0x06010FA7 RID: 69543 RVA: 0x00230B67 File Offset: 0x0022ED67
		public bool method_3(KeyValuePair<ArtilleryShellingZone, GClass645> x)
		{
			return x.Key.ID == this.serverProjectile.zoneID;
		}

		// Token: 0x0400D229 RID: 53801
		public ArtilleryServerProjectileClass serverProjectile;
	}
}
