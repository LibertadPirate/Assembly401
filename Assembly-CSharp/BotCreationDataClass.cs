using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000589 RID: 1417
public class BotCreationDataClass
{
	// Token: 0x170007D7 RID: 2007
	// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x0032C45C File Offset: 0x0032A65C
	public bool SpawnStopped
	{
		get
		{
			return this.CancellationTokenSource_0.Token.IsCancellationRequested;
		}
	}

	// Token: 0x170007D8 RID: 2008
	// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x00195546 File Offset: 0x00193746
	public bool KeepZoneOnSpawn
	{
		get
		{
			return this._profileData.KeepZoneOnSpawn;
		}
	}

	// Token: 0x06002DFA RID: 11770 RVA: 0x00195553 File Offset: 0x00193753
	public static BotCreationDataClass CreateWithoutProfile(IGetProfileData profileData)
	{
		return new BotCreationDataClass(profileData);
	}

	// Token: 0x06002DFB RID: 11771 RVA: 0x0032C47C File Offset: 0x0032A67C
	public static Task<BotCreationDataClass> Create(IGetProfileData profileData, IBotCreator botCreator, int count, GInterface22 token)
	{
		BotCreationDataClass.Struct64 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<BotCreationDataClass>.Create();
		@struct.profileData = profileData;
		@struct.botCreator = botCreator;
		@struct.count = count;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotCreationDataClass.Struct64>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002DFC RID: 11772 RVA: 0x0032C4D8 File Offset: 0x0032A6D8
	public BotCreationDataClass(IGetProfileData profileData)
	{
		this._profileData = profileData;
		this.Id = BotCreationDataClass.Int_0++;
		Singleton<BotEventHandler>.Instance.OnStopBotSpawn += this.StopSpawn;
	}

	// Token: 0x170007D9 RID: 2009
	// (get) Token: 0x06002DFD RID: 11773 RVA: 0x0019555B File Offset: 0x0019375B
	public EPlayerSide? Side
	{
		get
		{
			return this._profileData.Side;
		}
	}

	// Token: 0x170007DA RID: 2010
	// (get) Token: 0x06002DFE RID: 11774 RVA: 0x00195568 File Offset: 0x00193768
	public BotSpawnParams SpawnParams
	{
		get
		{
			return this._profileData.SpawnParams;
		}
	}

	// Token: 0x170007DB RID: 2011
	// (get) Token: 0x06002DFF RID: 11775 RVA: 0x00195575 File Offset: 0x00193775
	public int Count
	{
		get
		{
			return this.List_1.Count;
		}
	}

	// Token: 0x170007DC RID: 2012
	// (get) Token: 0x06002E00 RID: 11776 RVA: 0x00195582 File Offset: 0x00193782
	public int CountPositions
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x170007DD RID: 2013
	// (get) Token: 0x06002E01 RID: 11777 RVA: 0x0019558F File Offset: 0x0019378F
	public List<Profile> Profiles
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x06002E02 RID: 11778 RVA: 0x00195597 File Offset: 0x00193797
	public bool IsValidSpawnType(WildSpawnType type)
	{
		return this._profileData.IsValidSpawnType(type);
	}

	// Token: 0x06002E03 RID: 11779 RVA: 0x001955A5 File Offset: 0x001937A5
	public Profile ChooseProfile(List<Profile> simpleProfiles, bool withDelete)
	{
		return this._profileData.ChooseProfile(simpleProfiles, withDelete);
	}

	// Token: 0x06002E04 RID: 11780 RVA: 0x001955B4 File Offset: 0x001937B4
	public bool IsBossOrFollowerByTime()
	{
		return this._profileData.IsBossOrFollowerByTime();
	}

	// Token: 0x06002E05 RID: 11781 RVA: 0x0032C548 File Offset: 0x0032A748
	public void AddProfiles(List<Profile> profiles)
	{
		foreach (Profile profile in profiles)
		{
			this.AddProfile(profile);
		}
	}

	// Token: 0x06002E06 RID: 11782 RVA: 0x001955C1 File Offset: 0x001937C1
	public void StopSpawn()
	{
		this.CancellationTokenSource_0.Cancel();
		Singleton<BotEventHandler>.Instance.OnStopBotSpawn -= this.StopSpawn;
	}

	// Token: 0x06002E07 RID: 11783 RVA: 0x0032C598 File Offset: 0x0032A798
	public void SpawnProfiles(List<Profile> profiles)
	{
		foreach (Profile profile in profiles)
		{
			this.SpawnProfile(profile);
		}
	}

	// Token: 0x06002E08 RID: 11784 RVA: 0x001955E4 File Offset: 0x001937E4
	public void RemoveProfile(Profile profile)
	{
		BotCreationDataClass.List_2.Remove(profile.Id);
		this.List_1.Remove(profile);
	}

	// Token: 0x06002E09 RID: 11785 RVA: 0x00195604 File Offset: 0x00193804
	public void AddProfile(Profile profile)
	{
		BotCreationDataClass.List_2.Contains(profile.Id);
		BotCreationDataClass.List_2.Add(profile.Id);
		this.List_1.Add(profile);
	}

	// Token: 0x06002E0A RID: 11786 RVA: 0x00195633 File Offset: 0x00193833
	public void SpawnProfile(Profile profile)
	{
	}

	// Token: 0x06002E0B RID: 11787 RVA: 0x00195635 File Offset: 0x00193835
	public WaveInfoClass[] PrepareToLoadBackend(int count)
	{
		return this._profileData.PrepareToLoadBackend(count);
	}

	// Token: 0x06002E0C RID: 11788 RVA: 0x00195643 File Offset: 0x00193843
	public string GetDebugData()
	{
		return this._profileData.GetDebugData();
	}

	// Token: 0x06002E0D RID: 11789 RVA: 0x00195650 File Offset: 0x00193850
	public bool IsSpawnOnStart()
	{
		return this._profileData.IsSpawnOnStart();
	}

	// Token: 0x06002E0E RID: 11790 RVA: 0x0019565D File Offset: 0x0019385D
	public bool CanAtZoneByType(BotZone botZone, ZoneLeaveControllerClass botsControllerZonesLeaveController)
	{
		return this._profileData.CanAtZoneByType(botZone, botsControllerZonesLeaveController);
	}

	// Token: 0x06002E0F RID: 11791 RVA: 0x0019566C File Offset: 0x0019386C
	public string GetDebugLocalName()
	{
		return this._profileData.GetDebugLocalName();
	}

	// Token: 0x06002E10 RID: 11792 RVA: 0x0032C5E8 File Offset: 0x0032A7E8
	public BotCreationDataClass Separate(int spawnCount)
	{
		BotCreationDataClass botCreationDataClass = new BotCreationDataClass(this._profileData);
		botCreationDataClass.Ginterface22_0 = this.Ginterface22_0;
		botCreationDataClass.IBotCreator = this.IBotCreator;
		if (this.List_1.Count < spawnCount)
		{
			return botCreationDataClass;
		}
		IList<Profile> list = this.List_1.RandomElement(spawnCount);
		foreach (Profile profile in list)
		{
			this.List_1.Remove(profile);
			BotCreationDataClass.List_2.Remove(profile.Id);
			botCreationDataClass.RemoveProfile(profile);
		}
		botCreationDataClass.AddProfiles(list.ToList<Profile>());
		return botCreationDataClass;
	}

	// Token: 0x06002E11 RID: 11793 RVA: 0x00195679 File Offset: 0x00193879
	public void AddPosition(Vector3 spawnPointPosition, int corePointId)
	{
		this.List_0.Add(new GClass682(spawnPointPosition, corePointId, false));
	}

	// Token: 0x06002E12 RID: 11794 RVA: 0x0032C6A0 File Offset: 0x0032A8A0
	public GClass682 GetPosition()
	{
		foreach (GClass682 gclass in this.List_0)
		{
			if (!gclass.alreadyUsedToSpawn)
			{
				gclass.alreadyUsedToSpawn = true;
				return gclass;
			}
		}
		if (this.List_0.Count > 0)
		{
			return this.List_0.RandomElement<GClass682>();
		}
		return null;
	}

	// Token: 0x04002493 RID: 9363
	[NonSerialized]
	public List<GClass682> List_0 = new List<GClass682>();

	// Token: 0x04002494 RID: 9364
	public IGetProfileData _profileData;

	// Token: 0x04002495 RID: 9365
	[NonSerialized]
	public List<Profile> List_1 = new List<Profile>();

	// Token: 0x04002496 RID: 9366
	public int Id;

	// Token: 0x04002497 RID: 9367
	[NonSerialized]
	public static int Int_0 = 0;

	// Token: 0x04002498 RID: 9368
	public static int ProfilesLoadingProcess = 0;

	// Token: 0x04002499 RID: 9369
	[NonSerialized]
	public IBotCreator IBotCreator;

	// Token: 0x0400249A RID: 9370
	[NonSerialized]
	public GInterface22 Ginterface22_0;

	// Token: 0x0400249B RID: 9371
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x0400249C RID: 9372
	[NonSerialized]
	public static HashSet<string> HashSet_1 = new HashSet<string>();

	// Token: 0x0400249D RID: 9373
	[NonSerialized]
	public static List<string> List_2 = new List<string>();

	// Token: 0x0400249E RID: 9374
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();
}
