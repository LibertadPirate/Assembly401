using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

// Token: 0x02000451 RID: 1105
public class BotZone : MonoBehaviour
{
	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x060023DF RID: 9183 RVA: 0x0018ED85 File Offset: 0x0018CF85
	public int MaxPersons
	{
		get
		{
			return this._maxPersons;
		}
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x060023E0 RID: 9184 RVA: 0x0018ED8D File Offset: 0x0018CF8D
	// (set) Token: 0x060023E1 RID: 9185 RVA: 0x0018ED95 File Offset: 0x0018CF95
	public Vector3 CenterOfSpawnPoints { get; set; }

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x060023E2 RID: 9186 RVA: 0x00306D14 File Offset: 0x00304F14
	public ISpawnPoint[] SpawnPoints
	{
		get
		{
			ISpawnPoint[] result;
			if ((result = this._spawnPoints) == null)
			{
				List<SpawnPointMarker> spawnPointMarkers = this.SpawnPointMarkers;
				ISpawnPoint[] spawnPoints;
				if (spawnPointMarkers != null)
				{
					if ((spawnPoints = spawnPointMarkers.Select(new Func<SpawnPointMarker, ISpawnPoint>(BotZone.Class267.class267_0.method_0)).ToArray<ISpawnPoint>()) != null)
					{
						goto IL_4A;
					}
				}
				spawnPoints = Array.Empty<ISpawnPoint>();
				IL_4A:
				result = (this._spawnPoints = spawnPoints);
			}
			return result;
		}
	}

	// Token: 0x170005CA RID: 1482
	// (get) Token: 0x060023E3 RID: 9187 RVA: 0x0018ED9E File Offset: 0x0018CF9E
	public string NameZone
	{
		get
		{
			return base.name;
		}
	}

	// Token: 0x170005CB RID: 1483
	// (get) Token: 0x060023E4 RID: 9188 RVA: 0x0018EDA6 File Offset: 0x0018CFA6
	// (set) Token: 0x060023E5 RID: 9189 RVA: 0x0018EDAE File Offset: 0x0018CFAE
	public BotZoneDangerAreas ZoneDangerAreas { get; set; }

	// Token: 0x170005CC RID: 1484
	// (get) Token: 0x060023E6 RID: 9190 RVA: 0x0018EDB7 File Offset: 0x0018CFB7
	// (set) Token: 0x060023E7 RID: 9191 RVA: 0x0018EDBF File Offset: 0x0018CFBF
	public string ShortName { get; set; }

	// Token: 0x060023E8 RID: 9192 RVA: 0x0018EDC8 File Offset: 0x0018CFC8
	public void Awake()
	{
		this.method_0();
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x00306D74 File Offset: 0x00304F74
	public void Init(BotLocationModifier modifier, BotsController botsController)
	{
		this._botsController = botsController;
		this.ShortName = base.name;
		this.ShortName = this.ShortName.Replace("Bot", "");
		this.ShortName = this.ShortName.Replace("Zone", "");
		if (this.ShortName.Length < 2)
		{
			this.ShortName = base.name;
		}
		else
		{
			int num = Mathf.Min(10, this.ShortName.Length);
			num = Mathf.Clamp(num, 1, 20);
			this.ShortName = this.ShortName.Substring(0, num);
			if (this.ShortName.Length == 0)
			{
				this.ShortName = base.name;
			}
		}
		if (this.SpawnPoints != null)
		{
			int num2 = this.SpawnPoints.Length;
		}
		this.ZoneDangerAreas = new BotZoneDangerAreas();
		PatrolWay[] patrolWays = this.PatrolWays;
		for (int i = 0; i < patrolWays.Length; i++)
		{
			foreach (PatrolPoint patrolPoint in patrolWays[i].Points)
			{
				patrolPoint.Restore(botsController.CoversData.AICorePointsHolder);
			}
		}
		string name = base.gameObject.scene.name;
		this.Modifier = modifier;
		Vector3 a = Vector3.zero;
		if (this.SpawnPointMarkers != null && this.SpawnPointMarkers.Count > 0)
		{
			foreach (SpawnPointMarker spawnPointMarker in this.SpawnPointMarkers)
			{
				spawnPointMarker.BotZone = this;
				if (!BotZone.smethod_0(spawnPointMarker.transform.position))
				{
					spawnPointMarker.transform.Ground(true, 10f);
				}
				a += spawnPointMarker.Position;
			}
			this.CenterOfSpawnPoints = a / (float)this.SpawnPointMarkers.Count;
		}
		patrolWays = this.PatrolWays;
		for (int i = 0; i < patrolWays.Length; i++)
		{
			patrolWays[i].InitPoints();
		}
		if (this.SnipeZone && this.MaxPersons <= 0)
		{
			this._maxPersons = 2;
		}
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x00306FB8 File Offset: 0x003051B8
	public static bool smethod_0(Vector3 position)
	{
		NavMeshHit navMeshHit;
		NavMesh.SamplePosition(position, out navMeshHit, 0.6f, -1);
		return navMeshHit.hit;
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x00306FDC File Offset: 0x003051DC
	public void method_0()
	{
		this.method_1(base.gameObject);
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.GetComponent<SpawnPointMarker>() == null)
			{
				this.method_1(transform.gameObject);
			}
		}
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x0030705C File Offset: 0x0030525C
	public void method_1(GameObject obj)
	{
		Collider component = obj.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x0018EDD0 File Offset: 0x0018CFD0
	public bool IsValid()
	{
		return this.SpawnPointMarkers.Count > 0 && this.PatrolWays.Length != 0;
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x0018EDEC File Offset: 0x0018CFEC
	public void OnDrawGizmosSelected()
	{
		if (Application.isPlaying && this.ZoneDangerAreas != null)
		{
			this.ZoneDangerAreas.OnDrawGizmosSelected();
		}
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x0018EE08 File Offset: 0x0018D008
	public void ClearPools()
	{
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x00307080 File Offset: 0x00305280
	public bool HaveFreeSpace(int requestedCount)
	{
		if (this._maxPersons > 0 && this._botsController != null)
		{
			int count = this._botsController.Bots.GetListByZone(this).Count;
			return this._maxPersons - count >= requestedCount;
		}
		return true;
	}

	// Token: 0x04001963 RID: 6499
	public float DistanceCoef = 1f;

	// Token: 0x04001964 RID: 6500
	public int Id;

	// Token: 0x04001965 RID: 6501
	private const int NORMAL_SNIPERS_COUNT_PER_ZONE = 2;

	// Token: 0x04001966 RID: 6502
	[SerializeField]
	[FormerlySerializedAs("MaxPersons")]
	private int _maxPersons = -1;

	// Token: 0x04001967 RID: 6503
	public bool CanSpawnBoss;

	// Token: 0x04001968 RID: 6504
	public bool SnipeZone;

	// Token: 0x0400196A RID: 6506
	public PatrolWay[] PatrolWays;

	// Token: 0x0400196B RID: 6507
	public List<SpawnPointMarker> SpawnPointMarkers;

	// Token: 0x0400196C RID: 6508
	public UnspawnPoint[] UnSpawnPoints;

	// Token: 0x0400196D RID: 6509
	private ISpawnPoint[] _spawnPoints;

	// Token: 0x0400196E RID: 6510
	[HideInInspector]
	public bool HasPmcBotSpawns;

	// Token: 0x0400196F RID: 6511
	public BotLocationModifier Modifier;

	// Token: 0x04001970 RID: 6512
	private BotsController _botsController;

	// Token: 0x04001971 RID: 6513
	public BotZoneNavMeshCutter ZoneNavMeshCutters;

	// Token: 0x04001974 RID: 6516
	[HideInInspector]
	public string CoverPointCreatorPresetName;

	// Token: 0x04001975 RID: 6517
	public const int NORMAL_BOT_COUNT = 10;

	// Token: 0x020022D3 RID: 8915
	[CompilerGenerated]
	[Serializable]
	public class Class267
	{
		// Token: 0x06010F29 RID: 69417 RVA: 0x002305A1 File Offset: 0x0022E7A1
		public ISpawnPoint method_0(SpawnPointMarker marker)
		{
			return marker.SpawnPoint;
		}

		// Token: 0x0400D1C5 RID: 53701
		public static readonly BotZone.Class267 class267_0 = new BotZone.Class267();

		// Token: 0x0400D1C6 RID: 53702
		public static Func<SpawnPointMarker, ISpawnPoint> func_0;
	}
}
