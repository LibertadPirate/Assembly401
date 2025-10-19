using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001BDD RID: 7133
public class SpawnPointManagerClass : ISpawnPoints, IReadOnlyCollection<ISpawnPoint>, IEnumerable<ISpawnPoint>, IEnumerable
{
	// Token: 0x0600D84A RID: 55370 RVA: 0x00207466 File Offset: 0x00205666
	public SpawnPointManagerClass(Dictionary<ISpawnPoint, SpawnPointMarker> dictionary, SpawnPointManagerClass.Class407 logger)
	{
		this.Dictionary_0 = dictionary;
		this.Class407_0 = logger;
	}

	// Token: 0x17002508 RID: 9480
	// (get) Token: 0x0600D84B RID: 55371 RVA: 0x0020747C File Offset: 0x0020567C
	public int Count
	{
		get
		{
			return this.Dictionary_0.Count;
		}
	}

	// Token: 0x0600D84C RID: 55372 RVA: 0x00207489 File Offset: 0x00205689
	public IEnumerator<ISpawnPoint> GetEnumerator()
	{
		return this.Dictionary_0.Keys.GetEnumerator();
	}

	// Token: 0x0600D84D RID: 55373 RVA: 0x002074A0 File Offset: 0x002056A0
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600D84E RID: 55374 RVA: 0x0057988C File Offset: 0x00577A8C
	public ISpawnPoint CreateSpawnPoint(SpawnPointParams @params)
	{
		SpawnPointMarker spawnPointMarker = SpawnPointMarker.Create(@params, null);
		this.Dictionary_0.Add(spawnPointMarker.SpawnPoint, spawnPointMarker);
		return spawnPointMarker.SpawnPoint;
	}

	// Token: 0x0600D84F RID: 55375 RVA: 0x005798BC File Offset: 0x00577ABC
	public void DestroySpawnPoint(ISpawnPoint spawnPoint)
	{
		SpawnPointMarker spawnPointMarker;
		if (!this.Dictionary_0.TryGetValue(spawnPoint, out spawnPointMarker))
		{
			return;
		}
		this.Dictionary_0.Remove(spawnPoint);
		UnityEngine.Object.DestroyImmediate(spawnPointMarker.gameObject);
	}

	// Token: 0x0600D850 RID: 55376 RVA: 0x005798F4 File Offset: 0x00577AF4
	public void Validate()
	{
		foreach (KeyValuePair<ISpawnPoint, SpawnPointMarker> keyValuePair in this.Dictionary_0)
		{
			if (keyValuePair.Key.CorePointId <= 0)
			{
				keyValuePair.Value.BotZone != null;
			}
		}
	}

	// Token: 0x0600D851 RID: 55377 RVA: 0x00579964 File Offset: 0x00577B64
	[NotNull]
	public static SpawnPointManagerClass CreateFromScene([CanBeNull] DateTime? locationExportDateTime = null, [CanBeNull] SpawnPointParams[] parameters = null)
	{
		SpawnPointManagerClass.Class407 @class = new SpawnPointManagerClass.Class407();
		SpawnPointMarker[] array = GClass870.FindUnityObjectsOfType<SpawnPointMarker>();
		BotZone[] zones = GClass870.FindUnityObjectsOfType<BotZone>();
		if (parameters != null)
		{
			if (SpawnPointManagerClass.smethod_0(@class, locationExportDateTime))
			{
				array = SpawnPointManagerClass.smethod_1(@class, array, zones, parameters);
			}
			else
			{
				@class.LogError("Received spawn points will not be set.", Array.Empty<object>());
			}
		}
		SpawnPointManagerClass.smethod_3(zones);
		return new SpawnPointManagerClass(array.ToDictionary(new Func<SpawnPointMarker, ISpawnPoint>(SpawnPointManagerClass.Class2542.class2542_0.method_0), new Func<SpawnPointMarker, SpawnPointMarker>(SpawnPointManagerClass.Class2542.class2542_0.method_1)), @class);
	}

	// Token: 0x0600D852 RID: 55378 RVA: 0x005799FC File Offset: 0x00577BFC
	public static bool smethod_0([NotNull] LoggerClass logger, [CanBeNull] DateTime? locationDateTime)
	{
		if (locationDateTime == null)
		{
			logger.LogError("Unknown location(scene) export datetime.", Array.Empty<object>());
			return false;
		}
		LocationExportInfo locationExportInfo = GClass870.FindUnityObjectOfType<LocationExportInfo>();
		if (locationExportInfo == null)
		{
			logger.LogError("Can't get LocationExportInfo from scene.", Array.Empty<object>());
			return false;
		}
		bool result;
		if (!(result = (locationExportInfo.DateTime <= locationDateTime)))
		{
			logger.LogError(string.Format("The location(scene) has more recent information than the backend. Backend dateTime:{0} (UnixTime:{1}). Scene dateTime:{2} (UnixTime:{3}). Need to export scene from client to backend, server and local game json.", new object[]
			{
				locationDateTime.Value,
				locationDateTime.Value.ToUniversalTime().ToUnixTime(),
				locationExportInfo.DateTime,
				locationExportInfo.DateTime.ToUniversalTime().ToUnixTime()
			}), Array.Empty<object>());
		}
		return result;
	}

	// Token: 0x0600D853 RID: 55379 RVA: 0x00579ADC File Offset: 0x00577CDC
	[NotNull]
	public static SpawnPointMarker[] smethod_1([NotNull] LoggerClass logger, [NotNull] SpawnPointMarker[] markers, BotZone[] zones, [NotNull] SpawnPointParams[] parameters)
	{
		SpawnPointManagerClass.Class2543 @class = new SpawnPointManagerClass.Class2543();
		@class.ids = parameters.Select(new Func<SpawnPointParams, string>(SpawnPointManagerClass.Class2542.class2542_0.method_2)).ToArray<string>();
		SpawnPointMarker[] array = markers.Where(new Func<SpawnPointMarker, bool>(@class.method_0)).ToArray<SpawnPointMarker>();
		if (array.Length != 0)
		{
			logger.LogError(string.Format("Warning!!! {0} SpawnPointMarker will be deleted. They are exists on the location(scene), but not exists on backend.", array.Length), Array.Empty<object>());
			foreach (SpawnPointMarker spawnPointMarker in array)
			{
				UnityEngine.Object.DestroyImmediate(spawnPointMarker.gameObject);
				logger.LogInfo(string.Concat(new string[]
				{
					"Warning!!! Scene SpawnPointMarker Id",
					spawnPointMarker.SpawnPoint.Id,
					" Name:",
					spawnPointMarker.SpawnPoint.Name,
					" deleted."
				}), Array.Empty<object>());
			}
			markers = GClass870.FindUnityObjectsOfType<SpawnPointMarker>();
		}
		@class.ids = markers.Select(new Func<SpawnPointMarker, string>(SpawnPointManagerClass.Class2542.class2542_0.method_3)).ToArray<string>();
		SpawnPointParams[] array3 = parameters.Where(new Func<SpawnPointParams, bool>(@class.method_1)).ToArray<SpawnPointParams>();
		if (array3.Length != 0)
		{
			logger.LogError(string.Format("Warning!!! {0} SpawnPointMarker will be added. They are exists on the backend, but not exists on location(scene).", array3.Length), Array.Empty<object>());
			foreach (SpawnPointParams spawnPointParams in array3)
			{
				SpawnPointMarker spawnPointMarker2 = SpawnPointMarker.Create(spawnPointParams, null);
				logger.LogInfo(string.Concat(new string[]
				{
					"Warning!!! SpawnPointMarker Id",
					spawnPointParams.Id,
					" Name:",
					spawnPointMarker2.SpawnPoint.Name,
					" created."
				}), Array.Empty<object>());
			}
			markers = GClass870.FindUnityObjectsOfType<SpawnPointMarker>();
		}
		int num = 0;
		foreach (SpawnPointMarker spawnPointMarker3 in markers)
		{
			SpawnPointManagerClass.Class2544 class2 = new SpawnPointManagerClass.Class2544();
			class2.markerId = spawnPointMarker3.Id;
			SpawnPointParams spawnPointParams2 = parameters.SingleOrDefault(new Func<SpawnPointParams, bool>(class2.method_0));
			if (spawnPointParams2.Id == class2.markerId)
			{
				if (spawnPointMarker3.FixParams(spawnPointParams2, logger))
				{
					num++;
				}
			}
			else
			{
				logger.LogError("Can't find spawn point params with Id:" + class2.markerId, Array.Empty<object>());
			}
		}
		SpawnPointManagerClass.smethod_2(zones);
		if (num > 0)
		{
			logger.LogError(string.Format("SpawnPointMarkers fixes:{0}", num), Array.Empty<object>());
		}
		return markers;
	}

	// Token: 0x0600D854 RID: 55380 RVA: 0x00579D78 File Offset: 0x00577F78
	public static void smethod_2(BotZone[] zones)
	{
		for (int i = 0; i < zones.Length; i++)
		{
			zones[i].SpawnPointMarkers.RemoveAll(new Predicate<SpawnPointMarker>(SpawnPointManagerClass.Class2542.class2542_0.method_4));
		}
	}

	// Token: 0x0600D855 RID: 55381 RVA: 0x00579DC4 File Offset: 0x00577FC4
	public static void smethod_3(BotZone[] zones)
	{
		foreach (BotZone botZone in zones)
		{
			botZone.HasPmcBotSpawns = botZone.SpawnPointMarkers.Any(new Func<SpawnPointMarker, bool>(SpawnPointManagerClass.Class2542.class2542_0.method_5));
		}
	}

	// Token: 0x0400A5DE RID: 42462
	[NonSerialized]
	public Dictionary<ISpawnPoint, SpawnPointMarker> Dictionary_0;

	// Token: 0x0400A5DF RID: 42463
	[NonSerialized]
	public SpawnPointManagerClass.Class407 Class407_0;

	// Token: 0x0200327C RID: 12924
	public class Class407 : LoggerClass
	{
		// Token: 0x06014475 RID: 83061 RVA: 0x0025492E File Offset: 0x00252B2E
		public Class407() : base("maperrors", LoggerMode.Add, false)
		{
		}

		// Token: 0x04010F3E RID: 69438
		[NonSerialized]
		public const string String_0 = "maperrors";
	}

	// Token: 0x0200327D RID: 12925
	[CompilerGenerated]
	[Serializable]
	public class Class2542
	{
		// Token: 0x06014478 RID: 83064 RVA: 0x00254951 File Offset: 0x00252B51
		public ISpawnPoint method_0(SpawnPointMarker marker)
		{
			return marker.SpawnPoint;
		}

		// Token: 0x06014479 RID: 83065 RVA: 0x00254959 File Offset: 0x00252B59
		public SpawnPointMarker method_1(SpawnPointMarker marker)
		{
			return marker;
		}

		// Token: 0x0601447A RID: 83066 RVA: 0x0025495C File Offset: 0x00252B5C
		public string method_2(SpawnPointParams prm)
		{
			return prm.Id;
		}

		// Token: 0x0601447B RID: 83067 RVA: 0x00254964 File Offset: 0x00252B64
		public string method_3(SpawnPointMarker marker)
		{
			return marker.SpawnPoint.Id;
		}

		// Token: 0x0601447C RID: 83068 RVA: 0x00254971 File Offset: 0x00252B71
		public bool method_4(SpawnPointMarker marker)
		{
			return marker == null;
		}

		// Token: 0x0601447D RID: 83069 RVA: 0x0025497A File Offset: 0x00252B7A
		public bool method_5(SpawnPointMarker marker)
		{
			return marker.SpawnPoint.Categories.ContainBotPmcCategory();
		}

		// Token: 0x04010F3F RID: 69439
		public static readonly SpawnPointManagerClass.Class2542 class2542_0 = new SpawnPointManagerClass.Class2542();

		// Token: 0x04010F40 RID: 69440
		public static Func<SpawnPointMarker, ISpawnPoint> func_0;

		// Token: 0x04010F41 RID: 69441
		public static Func<SpawnPointMarker, SpawnPointMarker> func_1;

		// Token: 0x04010F42 RID: 69442
		public static Func<SpawnPointParams, string> func_2;

		// Token: 0x04010F43 RID: 69443
		public static Func<SpawnPointMarker, string> func_3;

		// Token: 0x04010F44 RID: 69444
		public static Predicate<SpawnPointMarker> predicate_0;

		// Token: 0x04010F45 RID: 69445
		public static Func<SpawnPointMarker, bool> func_4;
	}

	// Token: 0x0200327E RID: 12926
	[CompilerGenerated]
	public class Class2543
	{
		// Token: 0x0601447F RID: 83071 RVA: 0x00254994 File Offset: 0x00252B94
		public bool method_0(SpawnPointMarker marker)
		{
			return !this.ids.Contains(marker.SpawnPoint.Id);
		}

		// Token: 0x06014480 RID: 83072 RVA: 0x002549AF File Offset: 0x00252BAF
		public bool method_1(SpawnPointParams prm)
		{
			return !this.ids.Contains(prm.Id);
		}

		// Token: 0x04010F46 RID: 69446
		public string[] ids;
	}

	// Token: 0x0200327F RID: 12927
	[CompilerGenerated]
	public class Class2544
	{
		// Token: 0x06014482 RID: 83074 RVA: 0x002549CD File Offset: 0x00252BCD
		public bool method_0(SpawnPointParams p)
		{
			return p.Id == this.markerId;
		}

		// Token: 0x04010F47 RID: 69447
		public string markerId;
	}
}
