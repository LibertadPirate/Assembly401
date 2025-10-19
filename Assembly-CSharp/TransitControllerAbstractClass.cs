using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using EFT.Interactive;
using JsonType;

// Token: 0x0200101A RID: 4122
public abstract class TransitControllerAbstractClass : IDisposable
{
	// Token: 0x17001300 RID: 4864
	// (get) Token: 0x06007FAC RID: 32684 RVA: 0x001CD040 File Offset: 0x001CB240
	// (set) Token: 0x06007FAD RID: 32685 RVA: 0x001CD048 File Offset: 0x001CB248
	public TransferItemsControllerAbstractClass TransferItemsController { get; set; }

	// Token: 0x06007FAE RID: 32686 RVA: 0x00475A90 File Offset: 0x00473C90
	public TransitControllerAbstractClass(BackendConfigSettingsClass.TransitSettingsClass settings, LocationSettingsClass.Location.TransitParameters[] parameters)
	{
		this.TransitSettingsClass = settings;
		this.method_0(parameters);
		this.TransferItemsController = new GClass1901(Singleton<GameWorld>.Instance, settings, Singleton<AbstractGame>.Instance.GameType == EGameType.Offline);
	}

	// Token: 0x06007FAF RID: 32687 RVA: 0x00475B28 File Offset: 0x00473D28
	public void method_0(LocationSettingsClass.Location.TransitParameters[] parameters)
	{
		foreach (TransitPoint transitPoint in LocationScene.GetAllObjects<TransitPoint>(false).ToArray<TransitPoint>())
		{
			if (!(transitPoint == null))
			{
				if (parameters != null)
				{
					foreach (LocationSettingsClass.Location.TransitParameters transitParameters in parameters)
					{
						if (transitParameters.id == transitPoint.parameters.id)
						{
							transitPoint.parameters = transitParameters;
							break;
						}
					}
				}
				if (!transitPoint.parameters.active)
				{
					transitPoint.gameObject.SetActive(false);
				}
				else
				{
					transitPoint.Controller = this;
					this.Dictionary_0.Add(transitPoint.parameters.id, transitPoint);
				}
			}
		}
	}

	// Token: 0x06007FB0 RID: 32688 RVA: 0x00475BD8 File Offset: 0x00473DD8
	public void method_1()
	{
		foreach (LocationOrigin locationOrigin in LocationScene.GetAllObjects<LocationOrigin>(false).ToArray<LocationOrigin>())
		{
			if (!(locationOrigin == null))
			{
				this.locationOrigins.Add(locationOrigin);
			}
		}
	}

	// Token: 0x06007FB1 RID: 32689 RVA: 0x00475C18 File Offset: 0x00473E18
	public void method_2(ICollection<TransitPoint> activePoints, Player player)
	{
		TransitControllerAbstractClass.Class1183 @class = new TransitControllerAbstractClass.Class1183();
		@class.TransitControllerAbstractClass = this;
		@class.player = player;
		TransitDataClass transitDataClass = this.summonedTransits[@class.player.ProfileId];
		RunddansControllerAbstractClass runddansControllerAbstractClass;
		if (transitDataClass != null && transitDataClass.events && RunddansControllerAbstractClass.Exist<RunddansControllerAbstractClass>(out runddansControllerAbstractClass) && runddansControllerAbstractClass.IsNonExitLocation())
		{
			using (IEnumerator<TransitPoint> enumerator = activePoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.parameters.events)
					{
						this.DisableExits(@class.player);
						foreach (KeyValuePair<int, EventObject> keyValuePair in runddansControllerAbstractClass.Objects)
						{
							int num;
							EventObject eventObject;
							keyValuePair.Deconstruct(out num, out eventObject);
							EventObject eventObject2 = eventObject;
							Action value;
							if ((value = @class.action_0) == null)
							{
								value = (@class.action_0 = new Action(@class.method_0));
							}
							eventObject2.OnFinish += value;
						}
						break;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06007FB2 RID: 32690 RVA: 0x00475D38 File Offset: 0x00473F38
	public void EnablePoints(bool exceptEvents = true)
	{
		foreach (TransitPoint transitPoint in this.Dictionary_0.Values)
		{
			transitPoint.Enabled = (!exceptEvents || !transitPoint.parameters.events);
			if (!exceptEvents)
			{
				transitPoint.parameters.eventsEnable = true;
			}
		}
	}

	// Token: 0x06007FB3 RID: 32691 RVA: 0x00475DB4 File Offset: 0x00473FB4
	public void PauseEventPoints()
	{
		foreach (TransitPoint transitPoint in this.Dictionary_0.Values)
		{
			if (transitPoint.parameters.events && transitPoint.parameters.eventsEnable)
			{
				transitPoint.parameters.eventsEnable = false;
			}
		}
	}

	// Token: 0x06007FB4 RID: 32692 RVA: 0x00475E2C File Offset: 0x0047402C
	public static void DisableTransitPoints()
	{
		foreach (TransitPoint transitPoint in LocationScene.GetAllObjects<TransitPoint>(false).ToArray<TransitPoint>())
		{
			if (!(transitPoint == null))
			{
				transitPoint.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06007FB5 RID: 32693 RVA: 0x00475E6C File Offset: 0x0047406C
	public static bool Exist<T>(out T transitController) where T : TransitControllerAbstractClass
	{
		if (Singleton<GameWorld>.Instance != null)
		{
			T t = Singleton<GameWorld>.Instance.TransitController as T;
			if (t != null)
			{
				transitController = t;
				return true;
			}
		}
		transitController = default(T);
		return false;
	}

	// Token: 0x06007FB6 RID: 32694 RVA: 0x00475EB4 File Offset: 0x004740B4
	public static bool IsTransit(string profileId, out int count)
	{
		count = 0;
		TransitControllerAbstractClass transitControllerAbstractClass;
		return TransitControllerAbstractClass.Exist<TransitControllerAbstractClass>(out transitControllerAbstractClass) && transitControllerAbstractClass.IsTransitPlayer(profileId, out count);
	}

	// Token: 0x06007FB7 RID: 32695 RVA: 0x00475ED8 File Offset: 0x004740D8
	public bool IsTransitPlayer(string profileId, out int count)
	{
		TransitDataClass transitDataClass;
		if (this.summonedTransits.TryGetValue(profileId, out transitDataClass))
		{
			count = transitDataClass.count;
			return count > 0;
		}
		count = 0;
		return false;
	}

	// Token: 0x06007FB8 RID: 32696 RVA: 0x00475F08 File Offset: 0x00474108
	public static bool IsTransit(string profileId, out string location)
	{
		location = null;
		TransitControllerAbstractClass transitControllerAbstractClass;
		return TransitControllerAbstractClass.Exist<TransitControllerAbstractClass>(out transitControllerAbstractClass) && transitControllerAbstractClass.IsTransitPlayer(profileId, out location);
	}

	// Token: 0x06007FB9 RID: 32697 RVA: 0x00475F2C File Offset: 0x0047412C
	public bool IsTransitPlayer(string profileId, out string location)
	{
		TransitDataClass transitDataClass;
		if (this.summonedTransits.TryGetValue(profileId, out transitDataClass) && transitDataClass.maps.Length > 1)
		{
			location = transitDataClass.maps[transitDataClass.maps.Length - 2];
			return true;
		}
		location = null;
		return false;
	}

	// Token: 0x06007FBA RID: 32698 RVA: 0x00475F70 File Offset: 0x00474170
	public static bool TryGetTransitSpawnPoint(string profileId, List<ISpawnPoint> spawnPoints, IReadOnlyCollection<IPlayer> avoidPlayers, out ISpawnPoint spawnPoint, out string log)
	{
		TransitControllerAbstractClass.Struct304 @struct;
		@struct.spawnPoints = spawnPoints;
		spawnPoint = null;
		log = string.Empty;
		if (@struct.spawnPoints == null)
		{
			return false;
		}
		if (!TransitControllerAbstractClass.Exist<TransitControllerAbstractClass>(out @struct.controller))
		{
			return false;
		}
		string text;
		if (string.IsNullOrEmpty(profileId) || !@struct.controller.IsTransitPlayer(profileId, out text))
		{
			return TransitControllerAbstractClass.smethod_1(ref @struct);
		}
		LocationOrigin origin;
		if (!@struct.controller.method_5(text, out origin))
		{
			return TransitControllerAbstractClass.smethod_1(ref @struct);
		}
		spawnPoint = @struct.controller.method_3(@struct.spawnPoints, origin, avoidPlayers);
		string str = "Spawn point ";
		ISpawnPoint spawnPoint2 = spawnPoint;
		log = str + ((spawnPoint2 != null) ? spawnPoint2.Name : null) + " selected by transition from location: " + text;
		return spawnPoint != null && @struct.controller.usedSpawnPoints.Add(spawnPoint);
	}

	// Token: 0x06007FBB RID: 32699 RVA: 0x00476030 File Offset: 0x00474230
	public ISpawnPoint method_3(IEnumerable<ISpawnPoint> spawnPoints, LocationOrigin origin, IReadOnlyCollection<IPlayer> avoidPlayers)
	{
		float num = float.MaxValue;
		ISpawnPoint result = null;
		foreach (ISpawnPoint spawnPoint in spawnPoints)
		{
			if (!this.usedSpawnPoints.Contains(spawnPoint) && !this.method_4(spawnPoint) && !TransitControllerAbstractClass.smethod_0(avoidPlayers, spawnPoint))
			{
				float distanceSqr = origin.GetDistanceSqr(spawnPoint.Position);
				if (distanceSqr < num)
				{
					num = distanceSqr;
					result = spawnPoint;
				}
			}
		}
		return result;
	}

	// Token: 0x06007FBC RID: 32700 RVA: 0x004760B4 File Offset: 0x004742B4
	public bool method_4(ISpawnPoint point)
	{
		using (HashSet<ISpawnPoint>.Enumerator enumerator = this.usedSpawnPoints.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Collider.Contains(point.Position))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06007FBD RID: 32701 RVA: 0x0047611C File Offset: 0x0047431C
	public static bool smethod_0(IEnumerable<IPlayer> avoidPlayers, ISpawnPoint point)
	{
		foreach (IPlayer player in avoidPlayers)
		{
			if (point.Collider.Contains(player.Position))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06007FBE RID: 32702 RVA: 0x00476178 File Offset: 0x00474378
	public bool method_5(string location, out LocationOrigin origin)
	{
		foreach (LocationOrigin locationOrigin in this.locationOrigins)
		{
			if (locationOrigin.ContainLocation(location))
			{
				origin = locationOrigin;
				return true;
			}
		}
		origin = null;
		return false;
	}

	// Token: 0x06007FBF RID: 32703 RVA: 0x001CD051 File Offset: 0x001CB251
	public bool TryGetMarathon(MongoID profileId, out TransitDataClass transit)
	{
		return this.summonedTransits.TryGetValue(profileId, out transit);
	}

	// Token: 0x06007FC0 RID: 32704 RVA: 0x001CD065 File Offset: 0x001CB265
	public virtual bool DisableExits(Player player)
	{
		return ExfiltrationControllerClass.Instance.BannedPlayers.Add(player.Id);
	}

	// Token: 0x06007FC1 RID: 32705 RVA: 0x001CD07C File Offset: 0x001CB27C
	public virtual bool EnableExits(Player player)
	{
		return ExfiltrationControllerClass.Instance.BannedPlayers.Remove(player.Id);
	}

	// Token: 0x06007FC2 RID: 32706 RVA: 0x004761DC File Offset: 0x004743DC
	public TransitInteractionPacketStruct GetInteractPacket(int transitPointId, string keyId, EDateTime time)
	{
		return new TransitInteractionPacketStruct
		{
			hasInteraction = true,
			pointId = transitPointId,
			keyId = keyId,
			time = time
		};
	}

	// Token: 0x06007FC3 RID: 32707 RVA: 0x001CD093 File Offset: 0x001CB293
	public virtual void InteractWithTransit(Player player, TransitInteractionPacketStruct packet)
	{
	}

	// Token: 0x06007FC4 RID: 32708
	public abstract void InactivePointNotification(int playerId, int pointId);

	// Token: 0x06007FC5 RID: 32709
	public abstract void Sizes(Dictionary<int, byte> sizes);

	// Token: 0x06007FC6 RID: 32710
	public abstract void Timers(int pointId, Dictionary<int, ushort> timers);

	// Token: 0x06007FC7 RID: 32711 RVA: 0x001CD095 File Offset: 0x001CB295
	public virtual void Transit(TransitPoint point, int playersCount, string hash, Dictionary<string, ProfileKey> keys, Player player)
	{
	}

	// Token: 0x06007FC8 RID: 32712 RVA: 0x00476214 File Offset: 0x00474414
	public virtual void Dispose()
	{
		this.Dictionary_0.Clear();
		this.transitPlayers.Clear();
		this.summonedTransits.Clear();
		this.alreadyTransits.Clear();
		this.profileKeys.Clear();
		this.profileTime.Clear();
		this.locationOrigins.Clear();
		this.usedSpawnPoints.Clear();
	}

	// Token: 0x06007FC9 RID: 32713 RVA: 0x0047627C File Offset: 0x0047447C
	[CompilerGenerated]
	public static bool smethod_1(ref TransitControllerAbstractClass.Struct304 struct304_0)
	{
		foreach (ISpawnPoint item in struct304_0.controller.usedSpawnPoints)
		{
			struct304_0.spawnPoints.Remove(item);
		}
		return false;
	}

	// Token: 0x04006BF0 RID: 27632
	[NonSerialized]
	public BackendConfigSettingsClass.TransitSettingsClass TransitSettingsClass;

	// Token: 0x04006BF1 RID: 27633
	[NonSerialized]
	public Dictionary<int, TransitPoint> Dictionary_0 = new Dictionary<int, TransitPoint>();

	// Token: 0x04006BF2 RID: 27634
	public readonly Dictionary<string, int> transitPlayers = new Dictionary<string, int>();

	// Token: 0x04006BF3 RID: 27635
	public readonly Dictionary<string, TransitDataClass> summonedTransits = new Dictionary<string, TransitDataClass>();

	// Token: 0x04006BF4 RID: 27636
	public readonly Dictionary<string, AlreadyTransitDataClass> alreadyTransits = new Dictionary<string, AlreadyTransitDataClass>();

	// Token: 0x04006BF5 RID: 27637
	public readonly Dictionary<string, string> profileKeys = new Dictionary<string, string>();

	// Token: 0x04006BF6 RID: 27638
	public readonly Dictionary<string, EDateTime> profileTime = new Dictionary<string, EDateTime>();

	// Token: 0x04006BF7 RID: 27639
	public readonly List<LocationOrigin> locationOrigins = new List<LocationOrigin>();

	// Token: 0x04006BF8 RID: 27640
	public readonly HashSet<ISpawnPoint> usedSpawnPoints = new HashSet<ISpawnPoint>();

	// Token: 0x04006BF9 RID: 27641
	public Action<TransitPoint, Player> OnPlayerEnter;

	// Token: 0x04006BFA RID: 27642
	public Action<TransitPoint, Player> OnPlayerExit;

	// Token: 0x04006BFB RID: 27643
	public Action<ICollection<TransitPoint>> OnSetTimers;

	// Token: 0x04006BFC RID: 27644
	[CompilerGenerated]
	[NonSerialized]
	public TransferItemsControllerAbstractClass TransferItemsControllerAbstractClass;

	// Token: 0x02002966 RID: 10598
	[CompilerGenerated]
	public class Class1183
	{
		// Token: 0x060122AC RID: 74412 RVA: 0x0023DA01 File Offset: 0x0023BC01
		public void method_0()
		{
			this.TransitControllerAbstractClass.EnableExits(this.player);
		}

		// Token: 0x0400ED03 RID: 60675
		public TransitControllerAbstractClass TransitControllerAbstractClass;

		// Token: 0x0400ED04 RID: 60676
		public Player player;

		// Token: 0x0400ED05 RID: 60677
		public Action action_0;
	}

	// Token: 0x02002967 RID: 10599
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct304
	{
		// Token: 0x0400ED06 RID: 60678
		public TransitControllerAbstractClass controller;

		// Token: 0x0400ED07 RID: 60679
		public List<ISpawnPoint> spawnPoints;
	}
}
