using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Audio.RadioSystem;
using EFT;
using EFT.Airdrop;
using EFT.BufferZone;
using EFT.Game.Spawning;
using EFT.Hideout;
using EFT.Interactive;
using EFT.MovingPlatforms;
using EFT.SpeedTree;
using EFT.SynchronizableObjects;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020005D3 RID: 1491
[ExecuteInEditMode]
public class LocationScene : MonoBehaviour, IBotController
{
	// Token: 0x17000821 RID: 2081
	// (get) Token: 0x060030AE RID: 12462 RVA: 0x00196FEE File Offset: 0x001951EE
	public int Int32_0
	{
		get
		{
			return this.treeWinds.Length;
		}
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x00196FF8 File Offset: 0x001951F8
	public void method_0<T>(T[] array)
	{
		this.dictionary_0.Add(typeof(T), array);
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x00334178 File Offset: 0x00332378
	public T[] method_1<T>()
	{
		Array array;
		if (this.dictionary_0.TryGetValue(typeof(T), out array))
		{
			T[] array2 = array as T[];
			if (array2 != null)
			{
				return array2;
			}
		}
		return Array.Empty<T>();
	}

	// Token: 0x060030B1 RID: 12465 RVA: 0x00197010 File Offset: 0x00195210
	public static IEnumerable<T> GetAll<T>()
	{
		return LocationScene.LoadedScenes.SelectMany(new Func<LocationScene, IEnumerable<T>>(LocationScene.Class374<T>.class374_0.method_0));
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x003341B0 File Offset: 0x003323B0
	public static IEnumerable<T> GetAllObjects<T>(bool withDisabled = false) where T : Behaviour
	{
		LocationScene.Class377<T> @class = new LocationScene.Class377<T>();
		@class.withDisabled = withDisabled;
		return LocationScene.LoadedScenes.SelectMany(new Func<LocationScene, IEnumerable<T>>(@class.method_0));
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x0019703B File Offset: 0x0019523B
	public static IEnumerable<T> GetAllObjectsNoBehaviour<T>()
	{
		return LocationScene.LoadedScenes.SelectMany(new Func<LocationScene, IEnumerable<T>>(LocationScene.Class375<T>.class375_0.method_0));
	}

	// Token: 0x060030B4 RID: 12468 RVA: 0x00197066 File Offset: 0x00195266
	public static IEnumerable<T> GetAllObjectsAndWhenISayAllIActuallyMeanIt<T>() where T : Behaviour
	{
		return LocationScene.LoadedScenes.SelectMany(new Func<LocationScene, IEnumerable<T>>(LocationScene.Class376<T>.class376_0.method_0));
	}

	// Token: 0x060030B5 RID: 12469 RVA: 0x003341E0 File Offset: 0x003323E0
	public void Awake()
	{
		LocationScene.LoadedScenes.Add(this);
		this.method_0<StaticLoot>(this.StaticLoot);
		this.method_0<LootableContainer>(this.LootableContainers);
		this.method_0<WorldInteractiveObject>(this.WorldInteractiveObjects);
		if (this.SyncAbles != null)
		{
			this.method_0<ISyncAble>(this.SyncAbles);
		}
		if (this.TriggerEntities != null)
		{
			this.method_0<GInterface457>(this.TriggerEntities.Where(new Func<GameObject, bool>(LocationScene.Class373.class373_0.method_0)).SelectMany(new Func<GameObject, IEnumerable<GInterface457>>(LocationScene.Class373.class373_0.method_1)).Where(new Func<GInterface457, bool>(LocationScene.Class373.class373_0.method_2)).Distinct<GInterface457>().ToArray<GInterface457>());
		}
		if (this.ControlledLampGroups != null)
		{
			this.method_0<ControlledLampGroup>(this.ControlledLampGroups);
		}
		this.method_0<NavMeshDoorLink>(this.NavMeshLinks);
		this.method_0<SpawnPointMarker>(this.SpawnPointMarkers);
		this.method_0<BotZone>(this.BotZones);
		this.method_0<ExfiltrationPoint>(this.ExfiltrationPoints);
		this.method_0<AIPlaceInfo>(this.AIPlaceInfos);
		this.method_0<StationaryWeapon>(this.StationaryWeapons);
		this.method_0<MovingPlatform>(this.MovingPlatforms);
		this.method_0<BorderZone>(this.BorderZones);
		this.method_0<BaseRestrictableZone>(this.RestrictableZones);
		this.method_0<LampController>(this.Lamps);
		this.method_0<WindowBreaker>(this.Windows);
		this.method_0<SynchronizableObject>(this.SynchronizableObjects);
		this.method_0<AirdropPoint>(this.AirdropPoints);
		this.method_0<BufferZoneContainer>(this.BufferZoneContainers);
		this.method_0<TransitPoint>(this.TransitPoints);
		this.method_0<LocationOrigin>(this.LocationOrigins);
		this.method_0<EventObject>(this.EventObjects);
		this.method_0<FlameDamageTrigger>(this.FlameDamages);
		this.method_0<EventEnvironment>(this.EventEnvironments);
		this.method_0<HideoutController>(this.AreasControllers);
		if (this.AudioSources != null)
		{
			this.method_0<AudioSource>(this.AudioSources);
		}
		if (this.BroadcastPlayers != null)
		{
			this.method_0<ClientBroadcastPlayer>(this.BroadcastPlayers);
		}
		if (this.EventSoundContentChangers != null)
		{
			this.method_0<GInterface104>(this.EventSoundContentChangers.SelectMany(new Func<MonoBehaviour, IEnumerable<GInterface104>>(LocationScene.Class373.class373_0.method_3)).Distinct<GInterface104>().ToArray<GInterface104>());
		}
		this.method_0<TreeWind>(this.treeWinds);
		this.method_0<TreeWind.Settings>(this.treeWindSettingsPresets);
		Type typeFromHandle = typeof(Behaviour);
		foreach (KeyValuePair<Type, Array> keyValuePair in this.dictionary_0)
		{
			Type type;
			Array array;
			keyValuePair.Deconstruct(out type, out array);
			Type type2 = type;
			Array array2 = array;
			if (typeFromHandle.IsAssignableFrom(type2))
			{
				this.method_2(type2, (Behaviour[])array2);
			}
		}
		WorldInteractiveObject[] worldInteractiveObjects = this.WorldInteractiveObjects;
		for (int i = 0; i < worldInteractiveObjects.Length; i++)
		{
			Door door = worldInteractiveObjects[i] as Door;
			if (door != null)
			{
				LocationScene.DoorsCollisionColliders.AddRange(door.CollisionColliders);
			}
		}
	}

	// Token: 0x060030B6 RID: 12470 RVA: 0x003344F4 File Offset: 0x003326F4
	public void method_2(Type type, Behaviour[] objects)
	{
		if (objects == null)
		{
			return;
		}
		StringBuilder stringBuilder = null;
		for (int i = 0; i < objects.Length; i++)
		{
			Behaviour behaviour = objects[i];
			bool flag2;
			bool flag = !(flag2 = (behaviour == null)) && behaviour == null;
			if (flag2 || flag)
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				stringBuilder.AppendLine(string.Format("{0}: isRealNull:{1} isUnityNull:{2}", i, flag2, flag));
			}
		}
		if (stringBuilder != null)
		{
			Debug.LogErrorFormat(this, "LocationScene {0} has null {1}:\n{2}", new object[]
			{
				base.gameObject.scene.name,
				type.Name,
				stringBuilder
			});
		}
	}

	// Token: 0x060030B7 RID: 12471 RVA: 0x00197091 File Offset: 0x00195291
	public void OnDestroy()
	{
		LocationScene.LoadedScenes.Remove(this);
	}

	// Token: 0x060030B8 RID: 12472 RVA: 0x0019709F File Offset: 0x0019529F
	public void FillArrays()
	{
		this.FillArraysFrom(base.gameObject.scene);
	}

	// Token: 0x060030B9 RID: 12473 RVA: 0x00334598 File Offset: 0x00332798
	public void FillArraysFrom(Scene scene)
	{
		LocationScene.Struct73 @struct;
		@struct.scene = scene;
		this.StaticLoot = LocationScene.smethod_1<StaticLoot>(true, ref @struct);
		this.LootableContainers = LocationScene.smethod_1<LootableContainer>(true, ref @struct);
		this.WorldInteractiveObjects = LocationScene.smethod_1<WorldInteractiveObject>(true, ref @struct);
		this.SyncAbles = LocationScene.smethod_1<ISyncAble>(true, ref @struct);
		this.ControlledLampGroups = LocationScene.smethod_1<ControlledLampGroup>(true, ref @struct);
		this.TriggerEntities = LocationScene.smethod_1<GInterface457>(true, ref @struct).Where(new Func<GInterface457, bool>(LocationScene.Class373.class373_0.method_4)).Select(new Func<GInterface457, GameObject>(LocationScene.Class373.class373_0.method_5)).Distinct<GameObject>().ToArray<GameObject>();
		this.NavMeshLinks = LocationScene.smethod_1<NavMeshDoorLink>(true, ref @struct);
		this.SpawnPointMarkers = LocationScene.smethod_1<SpawnPointMarker>(true, ref @struct);
		this.BotZones = LocationScene.smethod_1<BotZone>(true, ref @struct);
		this.ExfiltrationPoints = LocationScene.smethod_1<ExfiltrationPoint>(true, ref @struct);
		this.AIPlaceInfos = LocationScene.smethod_1<AIPlaceInfo>(true, ref @struct);
		this.StationaryWeapons = LocationScene.smethod_1<StationaryWeapon>(true, ref @struct);
		this.MovingPlatforms = LocationScene.smethod_1<MovingPlatform>(true, ref @struct);
		this.BorderZones = LocationScene.smethod_1<BorderZone>(false, ref @struct);
		this.RestrictableZones = LocationScene.smethod_1<BaseRestrictableZone>(true, ref @struct);
		this.Lamps = LocationScene.smethod_1<LampController>(true, ref @struct);
		this.Windows = LocationScene.smethod_1<WindowBreaker>(false, ref @struct);
		this.SynchronizableObjects = LocationScene.smethod_1<SynchronizableObject>(true, ref @struct);
		this.AirdropPoints = LocationScene.smethod_1<AirdropPoint>(true, ref @struct);
		this.BufferZoneContainers = LocationScene.smethod_1<BufferZoneContainer>(true, ref @struct);
		this.TransitPoints = LocationScene.smethod_1<TransitPoint>(true, ref @struct);
		this.LocationOrigins = LocationScene.smethod_1<LocationOrigin>(true, ref @struct);
		this.EventObjects = LocationScene.smethod_1<EventObject>(true, ref @struct);
		this.FlameDamages = LocationScene.smethod_1<FlameDamageTrigger>(false, ref @struct);
		this.EventEnvironments = LocationScene.smethod_1<EventEnvironment>(true, ref @struct);
		this.AreasControllers = LocationScene.smethod_1<HideoutController>(true, ref @struct);
		this.AudioSources = LocationScene.smethod_1<AudioSource>(true, ref @struct);
		this.BroadcastPlayers = LocationScene.smethod_1<ClientBroadcastPlayer>(true, ref @struct);
		this.EventSoundContentChangers = LocationScene.smethod_1<GInterface104>(true, ref @struct).Select(new Func<GInterface104, MonoBehaviour>(LocationScene.Class373.class373_0.method_6)).Distinct<MonoBehaviour>().ToArray<MonoBehaviour>();
	}

	// Token: 0x060030BA RID: 12474 RVA: 0x001970B2 File Offset: 0x001952B2
	public void OnPreProcess()
	{
		this.method_3();
	}

	// Token: 0x060030BB RID: 12475 RVA: 0x003347C4 File Offset: 0x003329C4
	public void method_3()
	{
		LocationScene.Class379 @class = new LocationScene.Class379();
		@class.scene = base.gameObject.scene;
		this.treeWinds = (Application.isPlaying ? LocationScene.smethod_0<TreeWind>(ref @class.scene, true) : UnityEngine.Object.FindObjectsOfType<TreeWind>().Where(new Func<TreeWind, bool>(@class.method_0)).ToArray<TreeWind>());
		HashSet<TreeWind.Settings> hashSet = new HashSet<TreeWind.Settings>();
		foreach (TreeWind treeWind in this.treeWinds)
		{
			treeWind.FillSettings();
			hashSet.Add(treeWind.settings);
		}
		this.treeWindSettingsPresets = hashSet.ToArray<TreeWind.Settings>();
	}

	// Token: 0x060030BC RID: 12476 RVA: 0x00334860 File Offset: 0x00332A60
	public static T[] smethod_0<T>(ref Scene scene, bool includeInactive = true)
	{
		LocationScene.Class380<T> @class = new LocationScene.Class380<T>();
		@class.includeInactive = includeInactive;
		return scene.GetRootGameObjects().SelectMany(new Func<GameObject, IEnumerable<T>>(@class.method_0)).ToArray<T>();
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x001970E3 File Offset: 0x001952E3
	[CompilerGenerated]
	public static T[] smethod_1<T>(bool includeInactive = true, ref LocationScene.Struct73 struct73_0)
	{
		return LocationScene.smethod_0<T>(ref struct73_0.scene, includeInactive);
	}

	// Token: 0x04002661 RID: 9825
	public StaticLoot[] StaticLoot;

	// Token: 0x04002662 RID: 9826
	public LootableContainer[] LootableContainers;

	// Token: 0x04002663 RID: 9827
	public WorldInteractiveObject[] WorldInteractiveObjects;

	// Token: 0x04002664 RID: 9828
	public ISyncAble[] SyncAbles;

	// Token: 0x04002665 RID: 9829
	public ControlledLampGroup[] ControlledLampGroups;

	// Token: 0x04002666 RID: 9830
	public GameObject[] TriggerEntities;

	// Token: 0x04002667 RID: 9831
	public NavMeshDoorLink[] NavMeshLinks;

	// Token: 0x04002668 RID: 9832
	public SpawnPointMarker[] SpawnPointMarkers;

	// Token: 0x04002669 RID: 9833
	public BotZone[] BotZones;

	// Token: 0x0400266A RID: 9834
	public ExfiltrationPoint[] ExfiltrationPoints;

	// Token: 0x0400266B RID: 9835
	public AIPlaceInfo[] AIPlaceInfos;

	// Token: 0x0400266C RID: 9836
	public StationaryWeapon[] StationaryWeapons;

	// Token: 0x0400266D RID: 9837
	public MovingPlatform[] MovingPlatforms;

	// Token: 0x0400266E RID: 9838
	public BorderZone[] BorderZones;

	// Token: 0x0400266F RID: 9839
	public BaseRestrictableZone[] RestrictableZones;

	// Token: 0x04002670 RID: 9840
	public LampController[] Lamps;

	// Token: 0x04002671 RID: 9841
	public WindowBreaker[] Windows;

	// Token: 0x04002672 RID: 9842
	public SynchronizableObject[] SynchronizableObjects;

	// Token: 0x04002673 RID: 9843
	public AirdropPoint[] AirdropPoints;

	// Token: 0x04002674 RID: 9844
	public BufferZoneContainer[] BufferZoneContainers;

	// Token: 0x04002675 RID: 9845
	public TransitPoint[] TransitPoints;

	// Token: 0x04002676 RID: 9846
	public LocationOrigin[] LocationOrigins;

	// Token: 0x04002677 RID: 9847
	public EventObject[] EventObjects;

	// Token: 0x04002678 RID: 9848
	public FlameDamageTrigger[] FlameDamages;

	// Token: 0x04002679 RID: 9849
	public EventEnvironment[] EventEnvironments;

	// Token: 0x0400267A RID: 9850
	public HideoutController[] AreasControllers;

	// Token: 0x0400267B RID: 9851
	public AudioSource[] AudioSources;

	// Token: 0x0400267C RID: 9852
	public ClientBroadcastPlayer[] BroadcastPlayers;

	// Token: 0x0400267D RID: 9853
	public MonoBehaviour[] EventSoundContentChangers;

	// Token: 0x0400267E RID: 9854
	[HideInInspector]
	public TreeWind[] treeWinds;

	// Token: 0x0400267F RID: 9855
	[HideInInspector]
	public TreeWind.Settings[] treeWindSettingsPresets;

	// Token: 0x04002680 RID: 9856
	public static readonly List<LocationScene> LoadedScenes = new List<LocationScene>();

	// Token: 0x04002681 RID: 9857
	public static readonly List<Collider> DoorsCollisionColliders = new List<Collider>();

	// Token: 0x04002682 RID: 9858
	private readonly Dictionary<Type, Array> dictionary_0 = new Dictionary<Type, Array>();

	// Token: 0x020023A5 RID: 9125
	[CompilerGenerated]
	[Serializable]
	public class Class373
	{
		// Token: 0x0601119D RID: 70045 RVA: 0x00231BC7 File Offset: 0x0022FDC7
		public bool method_0(GameObject te)
		{
			return te != null;
		}

		// Token: 0x0601119E RID: 70046 RVA: 0x00231BD0 File Offset: 0x0022FDD0
		public IEnumerable<GInterface457> method_1(GameObject te)
		{
			return te.GetComponents<GInterface457>();
		}

		// Token: 0x0601119F RID: 70047 RVA: 0x00231BD8 File Offset: 0x0022FDD8
		public bool method_2(GInterface457 te)
		{
			return te != null;
		}

		// Token: 0x060111A0 RID: 70048 RVA: 0x00231BDE File Offset: 0x0022FDDE
		public IEnumerable<GInterface104> method_3(MonoBehaviour cc)
		{
			return cc.GetComponents<GInterface104>();
		}

		// Token: 0x060111A1 RID: 70049 RVA: 0x00231BE6 File Offset: 0x0022FDE6
		public bool method_4(GInterface457 te)
		{
			return te.OutputTriggerIds.Any<string>() || te.InputTriggerIds.Any<string>();
		}

		// Token: 0x060111A2 RID: 70050 RVA: 0x00231C02 File Offset: 0x0022FE02
		public GameObject method_5(GInterface457 te)
		{
			return te.GameObject;
		}

		// Token: 0x060111A3 RID: 70051 RVA: 0x00231C0A File Offset: 0x0022FE0A
		public MonoBehaviour method_6(GInterface104 cc)
		{
			return cc as MonoBehaviour;
		}

		// Token: 0x0400D4E6 RID: 54502
		public static readonly LocationScene.Class373 class373_0 = new LocationScene.Class373();

		// Token: 0x0400D4E7 RID: 54503
		public static Func<GameObject, bool> func_0;

		// Token: 0x0400D4E8 RID: 54504
		public static Func<GameObject, IEnumerable<GInterface457>> func_1;

		// Token: 0x0400D4E9 RID: 54505
		public static Func<GInterface457, bool> func_2;

		// Token: 0x0400D4EA RID: 54506
		public static Func<MonoBehaviour, IEnumerable<GInterface104>> func_3;

		// Token: 0x0400D4EB RID: 54507
		public static Func<GInterface457, bool> func_4;

		// Token: 0x0400D4EC RID: 54508
		public static Func<GInterface457, GameObject> func_5;

		// Token: 0x0400D4ED RID: 54509
		public static Func<GInterface104, MonoBehaviour> func_6;
	}

	// Token: 0x020023A6 RID: 9126
	[CompilerGenerated]
	[Serializable]
	public class Class374<T>
	{
		// Token: 0x060111A6 RID: 70054 RVA: 0x00231C26 File Offset: 0x0022FE26
		public IEnumerable<T> method_0(LocationScene scene)
		{
			return scene.method_1<T>();
		}

		// Token: 0x0400D4EE RID: 54510
		public static readonly LocationScene.Class374<T> class374_0 = new LocationScene.Class374<T>();

		// Token: 0x0400D4EF RID: 54511
		public static Func<LocationScene, IEnumerable<T>> func_0;
	}

	// Token: 0x020023A7 RID: 9127
	[CompilerGenerated]
	[Serializable]
	public class Class375<T>
	{
		// Token: 0x060111A9 RID: 70057 RVA: 0x00231C42 File Offset: 0x0022FE42
		public IEnumerable<T> method_0(LocationScene scene)
		{
			return scene.method_1<T>();
		}

		// Token: 0x0400D4F0 RID: 54512
		public static readonly LocationScene.Class375<T> class375_0 = new LocationScene.Class375<T>();

		// Token: 0x0400D4F1 RID: 54513
		public static Func<LocationScene, IEnumerable<T>> func_0;
	}

	// Token: 0x020023A8 RID: 9128
	[CompilerGenerated]
	[Serializable]
	public class Class376<T> where T : Behaviour
	{
		// Token: 0x060111AC RID: 70060 RVA: 0x00231C5E File Offset: 0x0022FE5E
		public IEnumerable<T> method_0(LocationScene x)
		{
			return x.method_1<T>();
		}

		// Token: 0x0400D4F2 RID: 54514
		public static readonly LocationScene.Class376<T> class376_0 = new LocationScene.Class376<T>();

		// Token: 0x0400D4F3 RID: 54515
		public static Func<LocationScene, IEnumerable<T>> func_0;
	}

	// Token: 0x020023A9 RID: 9129
	[CompilerGenerated]
	public class Class377<T> where T : Behaviour
	{
		// Token: 0x060111AE RID: 70062 RVA: 0x00650184 File Offset: 0x0064E384
		public IEnumerable<T> method_0(LocationScene scene)
		{
			LocationScene.Class378<T> @class = new LocationScene.Class378<T>();
			@class.class377_0 = this;
			@class.scene = scene;
			return @class.scene.method_1<T>().Where(new Func<T, bool>(@class.method_0));
		}

		// Token: 0x0400D4F4 RID: 54516
		public bool withDisabled;
	}

	// Token: 0x020023AA RID: 9130
	[CompilerGenerated]
	public class Class378<T> where T : Behaviour
	{
		// Token: 0x060111B0 RID: 70064 RVA: 0x006501C4 File Offset: 0x0064E3C4
		public bool method_0(T obj)
		{
			if (obj != null)
			{
				return this.class377_0.withDisabled || obj.isActiveAndEnabled;
			}
			Debug.LogError(string.Concat(new string[]
			{
				"Object of type ",
				typeof(T).Name,
				" on scene ",
				this.scene.gameObject.scene.name,
				" has been deleted. God, please fix it. Is unity null: ",
				(obj == null && obj != null).ToString()
			}));
			return false;
		}

		// Token: 0x0400D4F5 RID: 54517
		public LocationScene scene;

		// Token: 0x0400D4F6 RID: 54518
		public LocationScene.Class377<T> class377_0;
	}

	// Token: 0x020023AB RID: 9131
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct73
	{
		// Token: 0x0400D4F7 RID: 54519
		public Scene scene;
	}

	// Token: 0x020023AC RID: 9132
	[CompilerGenerated]
	public class Class379
	{
		// Token: 0x060111B2 RID: 70066 RVA: 0x00231C7E File Offset: 0x0022FE7E
		public bool method_0(TreeWind x)
		{
			return x.gameObject.scene == this.scene;
		}

		// Token: 0x0400D4F8 RID: 54520
		public Scene scene;
	}

	// Token: 0x020023AD RID: 9133
	[CompilerGenerated]
	public class Class380<T>
	{
		// Token: 0x060111B4 RID: 70068 RVA: 0x00231C9E File Offset: 0x0022FE9E
		public IEnumerable<T> method_0(GameObject x)
		{
			return x.GetComponentsInChildren<T>(this.includeInactive);
		}

		// Token: 0x0400D4F9 RID: 54521
		public bool includeInactive;
	}
}
