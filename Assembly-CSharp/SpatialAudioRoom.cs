using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;

// Token: 0x02000737 RID: 1847
[Serializable]
public class SpatialAudioRoom : MonoBehaviour, ISpatialAudioRoom, ISpatialRoom
{
	// Token: 0x17000999 RID: 2457
	// (get) Token: 0x06003D04 RID: 15620 RVA: 0x001A0007 File Offset: 0x0019E207
	public EAudioRoomTypeMask Type
	{
		get
		{
			return this._type;
		}
	}

	// Token: 0x1700099A RID: 2458
	// (get) Token: 0x06003D05 RID: 15621 RVA: 0x001A000F File Offset: 0x0019E20F
	// (set) Token: 0x06003D06 RID: 15622 RVA: 0x001A0017 File Offset: 0x0019E217
	public string Name { get; set; } = string.Empty;

	// Token: 0x1700099B RID: 2459
	// (get) Token: 0x06003D07 RID: 15623 RVA: 0x001A0020 File Offset: 0x0019E220
	// (set) Token: 0x06003D08 RID: 15624 RVA: 0x001A0028 File Offset: 0x0019E228
	public BoxCollider[] Colliders { get; set; }

	// Token: 0x1700099C RID: 2460
	// (get) Token: 0x06003D09 RID: 15625 RVA: 0x001A0031 File Offset: 0x0019E231
	public bool IsOutdoor
	{
		get
		{
			return this.Outdoor;
		}
	}

	// Token: 0x1700099D RID: 2461
	// (get) Token: 0x06003D0A RID: 15626 RVA: 0x001A0039 File Offset: 0x0019E239
	public bool IsIsolated
	{
		get
		{
			return this.Isolated;
		}
	}

	// Token: 0x1700099E RID: 2462
	// (get) Token: 0x06003D0B RID: 15627 RVA: 0x001A0041 File Offset: 0x0019E241
	public RoomAmbientData RoomAmbientData
	{
		get
		{
			return this.AmbientData;
		}
	}

	// Token: 0x1700099F RID: 2463
	// (get) Token: 0x06003D0C RID: 15628 RVA: 0x001A0049 File Offset: 0x0019E249
	public bool IsValid
	{
		get
		{
			return this.ID != -1 && this.IsInitialized;
		}
	}

	// Token: 0x06003D0D RID: 15629 RVA: 0x00363604 File Offset: 0x00361804
	public bool CheckIsolationRelation(ISpatialAudioRoom roomToCheck)
	{
		if (!this.Isolated)
		{
			return false;
		}
		using (List<SpatialAudioRoom.RoomConnection>.Enumerator enumerator = this.roomConnections.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.connectedRoom.ID == roomToCheck.ID)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x170009A0 RID: 2464
	// (get) Token: 0x06003D0E RID: 15630 RVA: 0x001A005C File Offset: 0x0019E25C
	// (set) Token: 0x06003D0F RID: 15631 RVA: 0x001A0064 File Offset: 0x0019E264
	public bool IsInitialized { get; set; }

	// Token: 0x170009A1 RID: 2465
	// (get) Token: 0x06003D10 RID: 15632 RVA: 0x001A006D File Offset: 0x0019E26D
	public short ID
	{
		get
		{
			return this._iD;
		}
	}

	// Token: 0x170009A2 RID: 2466
	// (get) Token: 0x06003D11 RID: 15633 RVA: 0x001A0075 File Offset: 0x0019E275
	public float RoomSize
	{
		get
		{
			return this._roomSize;
		}
	}

	// Token: 0x170009A3 RID: 2467
	// (get) Token: 0x06003D12 RID: 15634 RVA: 0x00363678 File Offset: 0x00361878
	public Vector3 Position
	{
		get
		{
			return this.Bounds.center;
		}
	}

	// Token: 0x170009A4 RID: 2468
	// (get) Token: 0x06003D13 RID: 15635 RVA: 0x001A007D File Offset: 0x0019E27D
	public Bounds Bounds
	{
		get
		{
			return this._bounds;
		}
	}

	// Token: 0x06003D14 RID: 15636 RVA: 0x001A0085 File Offset: 0x0019E285
	public virtual void Awake()
	{
		this.IsInitialized = false;
		this.method_1();
	}

	// Token: 0x06003D15 RID: 15637 RVA: 0x00363694 File Offset: 0x00361894
	public void method_0()
	{
		foreach (AudioTriggerArea audioTriggerArea in this.Areas)
		{
			audioTriggerArea.OnTriggerArea += this.method_7;
		}
	}

	// Token: 0x06003D16 RID: 15638 RVA: 0x001A0094 File Offset: 0x0019E294
	public bool IsRoomConnected(short roomID)
	{
		if (this._connectedRoomsIDs.Count == 0)
		{
			this.method_1();
		}
		return this._connectedRoomsIDs.Contains(roomID);
	}

	// Token: 0x06003D17 RID: 15639 RVA: 0x003636F4 File Offset: 0x003618F4
	public void Initialize()
	{
		this.method_6();
		if (!this.method_3())
		{
			return;
		}
		this.method_2();
		this._bounds = this.method_10();
		this.method_4();
		this.method_5();
		this.method_0();
		if (this._roomSize <= 0f)
		{
			this._roomSize = this.method_9();
		}
		this._roomAmbientSoundPlayer = new RoomAmbientSoundPlayer(this.AmbientData);
		this.IsInitialized = true;
	}

	// Token: 0x06003D18 RID: 15640 RVA: 0x001A00B5 File Offset: 0x0019E2B5
	public void PlayRoomToneSound()
	{
		this._roomAmbientSoundPlayer.Play();
	}

	// Token: 0x06003D19 RID: 15641 RVA: 0x001A00C2 File Offset: 0x0019E2C2
	public void StopRoomToneSound()
	{
		this._roomAmbientSoundPlayer.Stop(false);
	}

	// Token: 0x06003D1A RID: 15642 RVA: 0x00363768 File Offset: 0x00361968
	public void method_1()
	{
		this._connectedRoomsIDs.Clear();
		foreach (SpatialAudioRoom.RoomConnection roomConnection in this.roomConnections)
		{
			this._connectedRoomsIDs.Add(roomConnection.connectedRoom.ID);
		}
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x003637D8 File Offset: 0x003619D8
	public void method_2()
	{
		if (this.Areas.Count == 0)
		{
			return;
		}
		try
		{
			this.Colliders = new BoxCollider[this.Areas.Count];
			for (int i = 0; i < this.Areas.Count; i++)
			{
				this.Colliders[i] = this.Areas[i].GetCollider();
			}
		}
		catch (Exception)
		{
			this._logger.LogError(ESpatialAudioRoomError.NoValidTriggerCollider, this.Name);
		}
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x00363860 File Offset: 0x00361A60
	public bool method_3()
	{
		if (this.Areas == null)
		{
			this._logger.LogError(ESpatialAudioRoomError.AudioTriggerAreaIsNull, this.Name);
			return false;
		}
		foreach (SpatialAudioRoom.RoomConnection roomConnection in this.roomConnections)
		{
			if (roomConnection == null)
			{
				this._logger.LogError(ESpatialAudioRoomError.RoomConnectionIsNull, this.Name);
				return false;
			}
			if (roomConnection.connectedRoom == null)
			{
				this._logger.LogError(ESpatialAudioRoomError.ConnectedRoomIsNull, this.Name);
				return false;
			}
			if (roomConnection.connectingPortals == null)
			{
				this._logger.LogError(ESpatialAudioRoomError.ConnectedPortalIsNull, this.Name);
				return false;
			}
			if (roomConnection.connectingPortals.Any(new Func<BaseSpatialAudioPortal, bool>(SpatialAudioRoom.Class524.class524_0.method_0)))
			{
				this._logger.LogError(ESpatialAudioRoomError.ConnectedPortalIsNull, this.Name);
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x00363964 File Offset: 0x00361B64
	public void method_4()
	{
		foreach (SpatialAudioRoom.RoomConnection roomConnection in this.roomConnections)
		{
			BaseSpatialAudioPortal[] connectingPortals = roomConnection.connectingPortals;
			for (int i = 0; i < connectingPortals.Length; i++)
			{
				connectingPortals[i].SetConnectedRoom(this);
			}
		}
	}

	// Token: 0x06003D1E RID: 15646 RVA: 0x003639D0 File Offset: 0x00361BD0
	public void method_5()
	{
		foreach (SpatialAudioRoom.RoomConnection roomConnection in this.roomConnections)
		{
			foreach (BaseSpatialAudioPortal item in roomConnection.connectingPortals)
			{
				this.allPortals.Add(item);
			}
		}
	}

	// Token: 0x06003D1F RID: 15647 RVA: 0x001A00D0 File Offset: 0x0019E2D0
	public void method_6()
	{
	}

	// Token: 0x06003D20 RID: 15648 RVA: 0x00363A40 File Offset: 0x00361C40
	public void method_7(object sender, GEventArgs0 e)
	{
		if (!MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			return;
		}
		IPlayer player = e.Player;
		if (player != null && player.HealthController.IsAlive)
		{
			this.OnTriggerEvent(e);
			int id = player.Id;
			if (e.TriggerEventType == GEventArgs0.ETriggerEventType.TriggerEnter)
			{
				uint num;
				if (this._playersEnteredAreasCount.TryGetValue(id, out num))
				{
					if (num == 0U)
					{
						MonoBehaviourSingleton<SpatialAudioSystem>.Instance.AddPlayerCurrentRoom(this, player);
					}
					Dictionary<int, uint> playersEnteredAreasCount = this._playersEnteredAreasCount;
					int key = id;
					uint num2 = playersEnteredAreasCount[key];
					playersEnteredAreasCount[key] = num2 + 1U;
				}
				else
				{
					this._playersEnteredAreasCount.Add(id, 1U);
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.AddPlayerCurrentRoom(this, player);
				}
			}
			uint num3;
			if (e.TriggerEventType == GEventArgs0.ETriggerEventType.TriggerExit && this._playersEnteredAreasCount.TryGetValue(id, out num3))
			{
				num3 -= 1U;
				this._playersEnteredAreasCount[id] = num3;
				if (num3 == 0U)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.RemovePlayerCurrentRoom(this, player);
					this._playersEnteredAreasCount.Remove(id);
				}
			}
			return;
		}
	}

	// Token: 0x06003D21 RID: 15649 RVA: 0x001A00D2 File Offset: 0x0019E2D2
	public virtual void OnTriggerEvent(GEventArgs0 eventArgs)
	{
	}

	// Token: 0x06003D22 RID: 15650 RVA: 0x001A00D4 File Offset: 0x0019E2D4
	public void OnDestroy()
	{
		this.method_8();
		ISoundPlayer roomAmbientSoundPlayer = this._roomAmbientSoundPlayer;
		if (roomAmbientSoundPlayer == null)
		{
			return;
		}
		roomAmbientSoundPlayer.Stop(false);
	}

	// Token: 0x06003D23 RID: 15651 RVA: 0x00363B28 File Offset: 0x00361D28
	public void method_8()
	{
		foreach (AudioTriggerArea audioTriggerArea in this.Areas)
		{
			audioTriggerArea.OnTriggerArea -= this.method_7;
		}
	}

	// Token: 0x06003D24 RID: 15652 RVA: 0x00363B88 File Offset: 0x00361D88
	public float method_9()
	{
		if (this.Colliders != null && this.Colliders.Length != 0)
		{
			Vector3 size = this._bounds.size;
			float num = size.x * size.y * size.z;
			this._roomSize = (float)Math.Round((double)num, 1, MidpointRounding.AwayFromZero);
			return this._roomSize;
		}
		return this._roomSize;
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x00363BE4 File Offset: 0x00361DE4
	public bool IsConnected(int targetRoomID)
	{
		using (List<SpatialAudioRoom.RoomConnection>.Enumerator enumerator = this.roomConnections.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((int)enumerator.Current.connectedRoom.ID == targetRoomID)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003D26 RID: 15654 RVA: 0x001A00ED File Offset: 0x0019E2ED
	public List<ISpatialPortal> GetPortals()
	{
		return this.allPortals;
	}

	// Token: 0x06003D27 RID: 15655 RVA: 0x00363C48 File Offset: 0x00361E48
	public Bounds method_10()
	{
		this.method_2();
		if (this.Colliders != null && this.Colliders.Length != 0)
		{
			Bounds bounds = this.Colliders[0].bounds;
			for (int i = 1; i < this.Colliders.Length; i++)
			{
				bounds.Encapsulate(this.Colliders[i].bounds.min);
				bounds.Encapsulate(this.Colliders[i].bounds.max);
			}
			this._bounds = bounds;
			return bounds;
		}
		return new Bounds(base.transform.position, Vector3.zero);
	}

	// Token: 0x04003229 RID: 12841
	private const short INVALID_ID = -1;

	// Token: 0x0400322A RID: 12842
	private readonly GClass1151 _logger = new GClass1151();

	// Token: 0x0400322B RID: 12843
	[HideInInspector]
	public int priority;

	// Token: 0x0400322C RID: 12844
	[Range(0f, 1f)]
	public float WallOcclusion = 0.5f;

	// Token: 0x0400322E RID: 12846
	public List<AudioTriggerArea> Areas;

	// Token: 0x0400322F RID: 12847
	[SerializeField]
	private bool Outdoor;

	// Token: 0x04003230 RID: 12848
	[SerializeField]
	private bool Isolated;

	// Token: 0x04003231 RID: 12849
	[SerializeField]
	private EAudioRoomTypeMask _type = EAudioRoomTypeMask.IndoorGeneric;

	// Token: 0x04003232 RID: 12850
	[Tooltip("experimental options to fit room in scene geometry")]
	public bool FitToGeometry;

	// Token: 0x04003233 RID: 12851
	public List<SpatialAudioRoom.RoomConnection> roomConnections = new List<SpatialAudioRoom.RoomConnection>();

	// Token: 0x04003234 RID: 12852
	public List<ISpatialPortal> allPortals = new List<ISpatialPortal>();

	// Token: 0x04003235 RID: 12853
	[SerializeField]
	private short _iD;

	// Token: 0x04003236 RID: 12854
	[SerializeField]
	[HideInInspector]
	private float _roomSize;

	// Token: 0x04003237 RID: 12855
	[SerializeField]
	[HideInInspector]
	private Bounds _bounds;

	// Token: 0x04003238 RID: 12856
	public RoomAmbientData AmbientData;

	// Token: 0x04003239 RID: 12857
	private readonly Dictionary<int, uint> _playersEnteredAreasCount = new Dictionary<int, uint>();

	// Token: 0x0400323A RID: 12858
	private ISoundPlayer _roomAmbientSoundPlayer;

	// Token: 0x0400323B RID: 12859
	private HashSet<short> _connectedRoomsIDs = new HashSet<short>();

	// Token: 0x0400323E RID: 12862
	public bool OnlyWired = true;

	// Token: 0x0200248C RID: 9356
	[Serializable]
	public class RoomConnection
	{
		// Token: 0x0400D85D RID: 55389
		public SpatialAudioRoom connectedRoom;

		// Token: 0x0400D85E RID: 55390
		public BaseSpatialAudioPortal[] connectingPortals;
	}

	// Token: 0x0200248D RID: 9357
	[CompilerGenerated]
	[Serializable]
	public class Class524
	{
		// Token: 0x06011472 RID: 70770 RVA: 0x00233884 File Offset: 0x00231A84
		public bool method_0(BaseSpatialAudioPortal connectingPortal)
		{
			return connectingPortal == null;
		}

		// Token: 0x0400D85F RID: 55391
		public static readonly SpatialAudioRoom.Class524 class524_0 = new SpatialAudioRoom.Class524();

		// Token: 0x0400D860 RID: 55392
		public static Func<BaseSpatialAudioPortal, bool> func_0;
	}
}
