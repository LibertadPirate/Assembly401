using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using UnityEngine;

// Token: 0x02000E3E RID: 3646
public class ExfiltrationControllerClass
{
	// Token: 0x14000146 RID: 326
	// (add) Token: 0x06007157 RID: 29015 RVA: 0x0044C588 File Offset: 0x0044A788
	// (remove) Token: 0x06007158 RID: 29016 RVA: 0x0044C5C0 File Offset: 0x0044A7C0
	public event Action<ExfiltrationPoint> StatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ExfiltrationPoint> action = this.action_0;
			Action<ExfiltrationPoint> action2;
			do
			{
				action2 = action;
				Action<ExfiltrationPoint> value2 = (Action<ExfiltrationPoint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ExfiltrationPoint>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ExfiltrationPoint> action = this.action_0;
			Action<ExfiltrationPoint> action2;
			do
			{
				action2 = action;
				Action<ExfiltrationPoint> value2 = (Action<ExfiltrationPoint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ExfiltrationPoint>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000FCD RID: 4045
	// (get) Token: 0x06007159 RID: 29017 RVA: 0x001C40BB File Offset: 0x001C22BB
	public static ExfiltrationControllerClass Instance
	{
		get
		{
			return Singleton<GameWorld>.Instance.ExfiltrationController;
		}
	}

	// Token: 0x17000FCE RID: 4046
	// (get) Token: 0x0600715A RID: 29018 RVA: 0x001C40C7 File Offset: 0x001C22C7
	// (set) Token: 0x0600715B RID: 29019 RVA: 0x001C40CF File Offset: 0x001C22CF
	public GClass3721 SecretExfilitranionController { get; set; }

	// Token: 0x17000FCF RID: 4047
	// (get) Token: 0x0600715C RID: 29020 RVA: 0x001C40D8 File Offset: 0x001C22D8
	// (set) Token: 0x0600715D RID: 29021 RVA: 0x001C40E0 File Offset: 0x001C22E0
	public ExfiltrationPoint[] ExfiltrationPoints { get; set; }

	// Token: 0x17000FD0 RID: 4048
	// (get) Token: 0x0600715E RID: 29022 RVA: 0x001C40E9 File Offset: 0x001C22E9
	// (set) Token: 0x0600715F RID: 29023 RVA: 0x001C40F1 File Offset: 0x001C22F1
	public ScavExfiltrationPoint[] ScavExfiltrationPoints { get; set; }

	// Token: 0x17000FD1 RID: 4049
	// (get) Token: 0x06007160 RID: 29024 RVA: 0x001C40FA File Offset: 0x001C22FA
	// (set) Token: 0x06007161 RID: 29025 RVA: 0x001C4102 File Offset: 0x001C2302
	public SecretExfiltrationPoint[] SecretExfiltrationPoints { get; set; }

	// Token: 0x06007162 RID: 29026 RVA: 0x0044C5F8 File Offset: 0x0044A7F8
	public void InitAllExfiltrationPoints(MongoID locationId, LocationExitClass[] settings, GClass1432[] secretExitsSettings, bool justLoadSettings = false, string disabledScavExits = "", bool giveAuthority = true)
	{
		ExfiltrationPoint[] array = LocationScene.GetAllObjects<ExfiltrationPoint>(false).ToArray<ExfiltrationPoint>();
		this.ExfiltrationPoints = array.Where(new Func<ExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_0)).ToArray<ExfiltrationPoint>();
		this.ScavExfiltrationPoints = array.Where(new Func<ExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_1)).Cast<ScavExfiltrationPoint>().ToArray<ScavExfiltrationPoint>();
		this.SecretExfiltrationPoints = array.Where(new Func<ExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_2)).Cast<SecretExfiltrationPoint>().ToArray<SecretExfiltrationPoint>();
		this.List_0 = new List<ScavExfiltrationPoint>(this.ScavExfiltrationPoints.Length);
		this.List_1 = new List<ScavExfiltrationPoint>();
		foreach (ScavExfiltrationPoint scavExfiltrationPoint in this.ScavExfiltrationPoints)
		{
			SharedExfiltrationPoint sharedExfiltrationPoint = scavExfiltrationPoint as SharedExfiltrationPoint;
			if (sharedExfiltrationPoint != null && sharedExfiltrationPoint.IsMandatoryForScavs)
			{
				this.List_1.Add(scavExfiltrationPoint);
			}
			else
			{
				this.List_0.Add(scavExfiltrationPoint);
			}
		}
		UnityEngine.Random.InitState(EFTDateTimeClass.Now.Millisecond);
		foreach (ExfiltrationPoint exfiltrationPoint in this.ExfiltrationPoints)
		{
			ExfiltrationControllerClass.Class988 @class = new ExfiltrationControllerClass.Class988();
			@class.exitName = exfiltrationPoint.Settings.Name;
			LocationExitClass locationExitClass = settings.FirstOrDefault(new Func<LocationExitClass, bool>(@class.method_0));
			int num = Array.IndexOf<ExfiltrationPoint>(array, exfiltrationPoint) + 1;
			MongoID exfilId = locationId.Add(num + 1);
			if (locationExitClass != null)
			{
				exfiltrationPoint.LoadSettings(exfilId, locationExitClass, giveAuthority);
				if (!justLoadSettings && !this.method_0(exfiltrationPoint))
				{
					exfiltrationPoint.SetStatusLogged(EExfiltrationStatus.NotPresent, "ExfiltrationController.InitAllExfiltrationPoints-2");
				}
			}
			else
			{
				exfiltrationPoint.SetStatusLogged(EExfiltrationStatus.NotPresent, "ExfiltrationController.InitAllExfiltrationPoints-3");
			}
		}
		bool flag = secretExitsSettings == null;
		foreach (SecretExfiltrationPoint secretExfiltrationPoint in this.SecretExfiltrationPoints)
		{
			ExfiltrationControllerClass.Class989 class2 = new ExfiltrationControllerClass.Class989();
			if (flag)
			{
				secretExfiltrationPoint.SetStatusLogged(EExfiltrationStatus.NotPresent, "ExfiltrationController.InitAllExfiltrationPoints-4");
			}
			else
			{
				class2.exitName = secretExfiltrationPoint.Settings.Name;
				GClass1432 gclass = secretExitsSettings.FirstOrDefault(new Func<GClass1432, bool>(class2.method_0));
				int num2 = Array.IndexOf<ExfiltrationPoint>(array, secretExfiltrationPoint) + 1;
				MongoID exfilId2 = locationId.Add(num2 + 1);
				if (gclass != null)
				{
					secretExfiltrationPoint.LoadSettings(exfilId2, gclass, giveAuthority);
				}
				else
				{
					secretExfiltrationPoint.SetStatusLogged(EExfiltrationStatus.NotPresent, "ExfiltrationController.InitAllExfiltrationPoints-5");
				}
			}
		}
		this.SecretExfilitranionController = new GClass3722(this);
	}

	// Token: 0x06007163 RID: 29027 RVA: 0x0044C87C File Offset: 0x0044AA7C
	public void DisableExitsInteraction()
	{
		ExfiltrationPoint[] exfiltrationPoints = this.ExfiltrationPoints;
		for (int i = 0; i < exfiltrationPoints.Length; i++)
		{
			exfiltrationPoints[i].DisableInteraction();
		}
	}

	// Token: 0x06007164 RID: 29028 RVA: 0x0044C8A8 File Offset: 0x0044AAA8
	public void EnableExitsInteraction()
	{
		ExfiltrationPoint[] exfiltrationPoints = this.ExfiltrationPoints;
		for (int i = 0; i < exfiltrationPoints.Length; i++)
		{
			exfiltrationPoints[i].EnableInteraction();
		}
	}

	// Token: 0x06007165 RID: 29029 RVA: 0x001C410B File Offset: 0x001C230B
	public bool IsMyPlayerBanned()
	{
		return GamePlayerOwner.MyPlayer != null && this.BannedPlayers.Contains(GamePlayerOwner.MyPlayer.Id);
	}

	// Token: 0x06007166 RID: 29030 RVA: 0x0044C8D4 File Offset: 0x0044AAD4
	public void EventDisableAllExitsExceptOne(string exitNameToSave)
	{
		if (exitNameToSave.IsNullOrEmpty<char>())
		{
			Debug.LogError("Can't find proper exit point");
			return;
		}
		foreach (ExfiltrationPoint exfiltrationPoint in this.ExfiltrationPoints.Where(new Func<ExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_3)))
		{
			if (exfiltrationPoint.Settings.Name.Equals(exitNameToSave))
			{
				float exitTimeMultiplier = Singleton<BackendConfigSettingsClass>.Instance.EventSettings.ExitTimeMultiplier;
				exfiltrationPoint.Settings.ExfiltrationTime *= exitTimeMultiplier;
			}
			else
			{
				exfiltrationPoint.Status = EExfiltrationStatus.NotPresent;
			}
		}
	}

	// Token: 0x06007167 RID: 29031 RVA: 0x0044C994 File Offset: 0x0044AB94
	public void CancelExtractionForPlayer(Player player)
	{
		foreach (ExfiltrationPoint exfiltrationPoint in this.ExfiltrationPoints)
		{
			Action<ExfiltrationPoint, Player> onCancelExtraction = exfiltrationPoint.OnCancelExtraction;
			if (onCancelExtraction != null)
			{
				onCancelExtraction(exfiltrationPoint, player);
			}
		}
	}

	// Token: 0x06007168 RID: 29032 RVA: 0x001C4131 File Offset: 0x001C2331
	public ExfiltrationPoint[] EligiblePoints(Profile profile)
	{
		return this.EligiblePoints(string.IsNullOrEmpty(profile.Info.EntryPoint) ? string.Empty : profile.Info.EntryPoint.ToLower());
	}

	// Token: 0x06007169 RID: 29033 RVA: 0x0044C9D0 File Offset: 0x0044ABD0
	public ExfiltrationPoint[] EligiblePoints(string entryPointName)
	{
		ExfiltrationControllerClass.Class990 @class = new ExfiltrationControllerClass.Class990();
		@class.entryPointName = entryPointName;
		if (string.IsNullOrEmpty(@class.entryPointName))
		{
			this.LogDebug("<color=red>Attention! Entry point name is null or empty. Enabling ALL EPs...</color>", Array.Empty<object>());
		}
		ExfiltrationPoint[] source = (!string.IsNullOrEmpty(@class.entryPointName)) ? this.ExfiltrationPoints.Where(new Func<ExfiltrationPoint, bool>(@class.method_0)).ToArray<ExfiltrationPoint>() : new ExfiltrationPoint[0];
		foreach (ExfiltrationPoint exfiltrationPoint in source.Where(new Func<ExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_4)))
		{
			exfiltrationPoint.Settings.Name = Guid.NewGuid().ToString().Substring(0, 10);
		}
		return source.Where(new Func<ExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_5)).ToArray<ExfiltrationPoint>();
	}

	// Token: 0x0600716A RID: 29034 RVA: 0x001C4162 File Offset: 0x001C2362
	public SecretExfiltrationPoint[] SecretEligiblePoints()
	{
		return this.SecretExfiltrationPoints.Where(new Func<SecretExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_6)).ToArray<SecretExfiltrationPoint>();
	}

	// Token: 0x0600716B RID: 29035 RVA: 0x001C4193 File Offset: 0x001C2393
	public bool method_0(ExfiltrationPoint trigger)
	{
		return UnityEngine.Random.Range(0f, 100f) <= trigger.Settings.Chance;
	}

	// Token: 0x0600716C RID: 29036 RVA: 0x0044CAE0 File Offset: 0x0044ACE0
	public void WriteStates(EFTWriterClass writer)
	{
		ExfiltrationPoint[] array = this.ExfiltrationPoints.Concat(this.SecretExfiltrationPoints).ToArray<ExfiltrationPoint>();
		writer.WriteShort((short)array.Length);
		foreach (ExfiltrationPoint exfiltrationPoint in array)
		{
			writer.WriteString(exfiltrationPoint.Settings.Name);
			writer.WriteByte((byte)exfiltrationPoint.Status);
			writer.WriteInt(exfiltrationPoint.Settings.StartTime);
			if (exfiltrationPoint.Status == EExfiltrationStatus.Countdown)
			{
				writer.WriteShort((short)exfiltrationPoint.ExfiltrationStartTime);
			}
			writer.WriteShort((short)exfiltrationPoint.QueuedPlayers.Count);
			foreach (string value in exfiltrationPoint.QueuedPlayers)
			{
				writer.WriteString(value);
			}
			SecretExfiltrationPoint secretExfiltrationPoint = exfiltrationPoint as SecretExfiltrationPoint;
			if (secretExfiltrationPoint != null)
			{
				writer.WriteBool(true);
				writer.WriteBool(secretExfiltrationPoint.ItemTransferred);
			}
			else
			{
				writer.WriteBool(false);
			}
		}
	}

	// Token: 0x0600716D RID: 29037 RVA: 0x0044CBEC File Offset: 0x0044ADEC
	public void ReadStates(EFTReaderClass reader)
	{
		short num = reader.ReadShort();
		ExfiltrationPoint[] source = this.ExfiltrationPoints.Concat(this.SecretExfiltrationPoints).ToArray<ExfiltrationPoint>();
		int i = 0;
		while (i < (int)num)
		{
			ExfiltrationControllerClass.Class991 @class = new ExfiltrationControllerClass.Class991();
			@class.name = reader.ReadString();
			int num2 = -1;
			EExfiltrationStatus eexfiltrationStatus = (EExfiltrationStatus)reader.ReadByte();
			int startTime = reader.ReadInt();
			if (eexfiltrationStatus == EExfiltrationStatus.Countdown)
			{
				num2 = (int)reader.ReadShort();
			}
			short num3 = reader.ReadShort();
			List<string> list = new List<string>();
			for (int j = 0; j < (int)num3; j++)
			{
				list.Add(reader.ReadString());
			}
			bool flag;
			bool itemTransferred = (flag = reader.ReadBool()) && reader.ReadBool();
			ExfiltrationPoint exfiltrationPoint = source.FirstOrDefault(new Func<ExfiltrationPoint, bool>(@class.method_0));
			if (exfiltrationPoint != null && !flag)
			{
				exfiltrationPoint.Status = eexfiltrationStatus;
				exfiltrationPoint.Settings.StartTime = startTime;
				if (num2 > 0)
				{
					exfiltrationPoint.ExfiltrationStartTime = (float)num2;
				}
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string playerId = enumerator.Current;
						exfiltrationPoint.OnItemTransferred(playerId);
					}
					goto IL_1B9;
				}
				goto IL_11C;
			}
			goto IL_11C;
			IL_1B9:
			i++;
			continue;
			IL_11C:
			if (flag)
			{
				SecretExfiltrationPoint secretExfiltrationPoint = exfiltrationPoint as SecretExfiltrationPoint;
				if (secretExfiltrationPoint != null)
				{
					if (secretExfiltrationPoint.Status != EExfiltrationStatus.Hidden)
					{
						exfiltrationPoint.Status = eexfiltrationStatus;
					}
					exfiltrationPoint.Settings.StartTime = startTime;
					if (num2 > 0)
					{
						exfiltrationPoint.ExfiltrationStartTime = (float)num2;
					}
					foreach (string playerId2 in list)
					{
						exfiltrationPoint.OnItemTransferred(playerId2);
					}
					secretExfiltrationPoint.ItemTransferred = itemTransferred;
					goto IL_1B9;
				}
			}
			this.LogError("Exfiltration point {0} is missing", new object[]
			{
				@class.name
			});
			goto IL_1B9;
		}
	}

	// Token: 0x0600716E RID: 29038 RVA: 0x0044CDDC File Offset: 0x0044AFDC
	public void UpdatePoint(string name, EExfiltrationStatus command, List<string> queuedPlayers, bool itemTransferred)
	{
		ExfiltrationControllerClass.Class992 @class = new ExfiltrationControllerClass.Class992();
		@class.name = name;
		ExfiltrationPoint exfiltrationPoint = this.ExfiltrationPoints.FirstOrDefault(new Func<ExfiltrationPoint, bool>(@class.method_0));
		if (!(exfiltrationPoint == null))
		{
			exfiltrationPoint.Status = command;
			foreach (string playerId in queuedPlayers)
			{
				exfiltrationPoint.OnItemTransferred(playerId);
			}
			if (command == EExfiltrationStatus.Countdown && exfiltrationPoint.ExfiltrationStartTime <= 0f)
			{
				exfiltrationPoint.ExfiltrationStartTime = Singleton<AbstractGame>.Instance.GameTimer.PastTimeSeconds();
			}
			return;
		}
		ScavExfiltrationPoint scavExfiltrationPoint = this.ScavExfiltrationPoints.FirstOrDefault(new Func<ScavExfiltrationPoint, bool>(@class.method_1));
		if (scavExfiltrationPoint != null)
		{
			scavExfiltrationPoint.Status = command;
			return;
		}
		SecretExfiltrationPoint secretExfiltrationPoint = this.SecretExfiltrationPoints.FirstOrDefault(new Func<SecretExfiltrationPoint, bool>(@class.method_2));
		if (!(secretExfiltrationPoint != null))
		{
			this.LogDebug("{0} ep does not exist", new object[]
			{
				@class.name
			});
			return;
		}
		if (secretExfiltrationPoint.Status != EExfiltrationStatus.Hidden)
		{
			secretExfiltrationPoint.Status = command;
		}
		foreach (string playerId2 in queuedPlayers)
		{
			secretExfiltrationPoint.OnItemTransferred(playerId2);
		}
		secretExfiltrationPoint.ItemTransferred = itemTransferred;
		if (command == EExfiltrationStatus.Countdown && secretExfiltrationPoint.ExfiltrationStartTime <= 0f)
		{
			secretExfiltrationPoint.ExfiltrationStartTime = Singleton<AbstractGame>.Instance.GameTimer.PastTimeSeconds();
			return;
		}
	}

	// Token: 0x0600716F RID: 29039 RVA: 0x001C41B4 File Offset: 0x001C23B4
	public void Dispose()
	{
		this.action_0 = null;
		GClass3721 secretExfilitranionController = this.SecretExfilitranionController;
		if (secretExfilitranionController == null)
		{
			return;
		}
		secretExfilitranionController.Dispose();
	}

	// Token: 0x06007170 RID: 29040 RVA: 0x0044CF74 File Offset: 0x0044B174
	public void ScavExfiltrationClaim(Vector3 position, string profileId, int count)
	{
		ExfiltrationControllerClass.Class993 @class = new ExfiltrationControllerClass.Class993();
		@class.position = position;
		this.RemoveProfileIdFromPoints(profileId);
		foreach (ScavExfiltrationPoint point in this.List_1)
		{
			this.AssignScavIdToPoint(point, profileId);
		}
		List<ScavExfiltrationPoint> list = this.List_0.OrderByDescending(new Func<ScavExfiltrationPoint, float>(@class.method_0)).ToList<ScavExfiltrationPoint>();
		this.LogDebug("ScavExfiltrationClaim ({0}): {1} exits. Available: {2}", new object[]
		{
			profileId,
			count,
			list.Count
		});
		for (int i = 0; i < count; i++)
		{
			int maxExclusive = (int)((float)list.Count / 2f + 0.9f);
			ScavExfiltrationPoint scavExfiltrationPoint = list[UnityEngine.Random.Range(0, maxExclusive)];
			this.AssignScavIdToPoint(scavExfiltrationPoint, profileId);
			list.Remove(scavExfiltrationPoint);
			if (list.Count < 1)
			{
				return;
			}
		}
	}

	// Token: 0x06007171 RID: 29041 RVA: 0x0044D078 File Offset: 0x0044B278
	public int GetScavExfiltrationMask(string profileId)
	{
		int num = 0;
		for (int i = 0; i < this.ScavExfiltrationPoints.Length; i++)
		{
			if (this.ScavExfiltrationPoints[i].EligibleIds.Contains(profileId))
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	// Token: 0x06007172 RID: 29042 RVA: 0x0044D0BC File Offset: 0x0044B2BC
	public void RemoveProfileIdFromPoints(string profileId)
	{
		foreach (ScavExfiltrationPoint scavExfiltrationPoint in this.ScavExfiltrationPoints)
		{
			if (scavExfiltrationPoint.EligibleIds.Remove(profileId) && scavExfiltrationPoint.EligibleIds.Count < 1 && !(scavExfiltrationPoint is SharedExfiltrationPoint))
			{
				scavExfiltrationPoint.SetStatusLogged(EExfiltrationStatus.NotPresent, "RemoveProfileIdFromPoints");
			}
		}
	}

	// Token: 0x06007173 RID: 29043 RVA: 0x0044D114 File Offset: 0x0044B314
	public ExfiltrationPoint[] ScavExfiltrationClaim(int mask, string profileId)
	{
		this.RemoveProfileIdFromPoints(profileId);
		List<ExfiltrationPoint> list = new List<ExfiltrationPoint>();
		this.LogDebug("ScavExfiltrationClaim {2}: {0} mask, exits: {1}", new object[]
		{
			Convert.ToString(mask, 2),
			this.ScavExfiltrationPoints.Length,
			profileId
		});
		for (int i = 0; i < 31; i++)
		{
			if ((mask & 1 << i) != 0)
			{
				ScavExfiltrationPoint scavExfiltrationPoint = this.ScavExfiltrationPoints[i];
				scavExfiltrationPoint.EligibleIds.Add(profileId);
				if (scavExfiltrationPoint.Status != EExfiltrationStatus.RegularMode && !(scavExfiltrationPoint is SharedExfiltrationPoint))
				{
					scavExfiltrationPoint.SetStatusLogged(EExfiltrationStatus.RegularMode, "ExfiltrationController.ScavExfiltrationClaim()");
				}
				list.Add(scavExfiltrationPoint);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06007174 RID: 29044 RVA: 0x001C41CD File Offset: 0x001C23CD
	public SecretExfiltrationPoint[] GetScavSecretExits()
	{
		return this.SecretExfiltrationPoints.Where(new Func<SecretExfiltrationPoint, bool>(ExfiltrationControllerClass.Class987.class987_0.method_7)).ToArray<SecretExfiltrationPoint>();
	}

	// Token: 0x06007175 RID: 29045 RVA: 0x001C41FE File Offset: 0x001C23FE
	public void AssignScavIdToPoint(ScavExfiltrationPoint point, string profileId)
	{
		if (point.Status != EExfiltrationStatus.RegularMode && !(point is SharedExfiltrationPoint))
		{
			point.SetStatusLogged(EExfiltrationStatus.RegularMode, "ExfiltrationController.AssignScavIdToPoint()");
		}
		if (!point.EligibleIds.Contains(profileId))
		{
			point.EligibleIds.Add(profileId);
		}
	}

	// Token: 0x06007176 RID: 29046 RVA: 0x001C4237 File Offset: 0x001C2437
	public void LogDebug(string message, params object[] args)
	{
	}

	// Token: 0x06007177 RID: 29047 RVA: 0x001C4239 File Offset: 0x001C2439
	public void LogInfo(string message, params object[] args)
	{
	}

	// Token: 0x06007178 RID: 29048 RVA: 0x001C423B File Offset: 0x001C243B
	public void LogError(string message, params object[] args)
	{
	}

	// Token: 0x06007179 RID: 29049 RVA: 0x0044D1B4 File Offset: 0x0044B3B4
	public void InitSecretExfils(Player player)
	{
		SecretExfiltrationPoint[] secretExfiltrationPoints = this.SecretExfiltrationPoints;
		for (int i = 0; i < secretExfiltrationPoints.Length; i++)
		{
			secretExfiltrationPoints[i].InitSecretExfilPoint(player);
		}
	}

	// Token: 0x0400623C RID: 25148
	[CompilerGenerated]
	private Action<ExfiltrationPoint> action_0;

	// Token: 0x0400623D RID: 25149
	public readonly GClass728 Logger = new GClass728();

	// Token: 0x0400623E RID: 25150
	[CompilerGenerated]
	[NonSerialized]
	public GClass3721 Gclass3721_0;

	// Token: 0x0400623F RID: 25151
	[CompilerGenerated]
	[NonSerialized]
	public ExfiltrationPoint[] ExfiltrationPoint_0;

	// Token: 0x04006240 RID: 25152
	[CompilerGenerated]
	[NonSerialized]
	public ScavExfiltrationPoint[] ScavExfiltrationPoint_0;

	// Token: 0x04006241 RID: 25153
	[CompilerGenerated]
	[NonSerialized]
	public SecretExfiltrationPoint[] SecretExfiltrationPoint_0;

	// Token: 0x04006242 RID: 25154
	public readonly HashSet<int> BannedPlayers = new HashSet<int>();

	// Token: 0x04006243 RID: 25155
	[NonSerialized]
	public List<ScavExfiltrationPoint> List_0;

	// Token: 0x04006244 RID: 25156
	[NonSerialized]
	public List<ScavExfiltrationPoint> List_1;

	// Token: 0x02002814 RID: 10260
	[CompilerGenerated]
	[Serializable]
	public class Class987
	{
		// Token: 0x06011ED1 RID: 73425 RVA: 0x0023ADA4 File Offset: 0x00238FA4
		public bool method_0(ExfiltrationPoint x)
		{
			return (!(x is ScavExfiltrationPoint) && !(x is SecretExfiltrationPoint)) || x is SharedExfiltrationPoint;
		}

		// Token: 0x06011ED2 RID: 73426 RVA: 0x0023ADC1 File Offset: 0x00238FC1
		public bool method_1(ExfiltrationPoint x)
		{
			return x is ScavExfiltrationPoint;
		}

		// Token: 0x06011ED3 RID: 73427 RVA: 0x0023ADCC File Offset: 0x00238FCC
		public bool method_2(ExfiltrationPoint x)
		{
			return x is SecretExfiltrationPoint;
		}

		// Token: 0x06011ED4 RID: 73428 RVA: 0x0023ADD7 File Offset: 0x00238FD7
		public bool method_3(ExfiltrationPoint point)
		{
			return point.Status != EExfiltrationStatus.NotPresent;
		}

		// Token: 0x06011ED5 RID: 73429 RVA: 0x0023ADE5 File Offset: 0x00238FE5
		public bool method_4(ExfiltrationPoint x)
		{
			return string.IsNullOrEmpty(x.Settings.Name);
		}

		// Token: 0x06011ED6 RID: 73430 RVA: 0x0023ADF7 File Offset: 0x00238FF7
		public bool method_5(ExfiltrationPoint x)
		{
			return x.Settings.Chance > 0f;
		}

		// Token: 0x06011ED7 RID: 73431 RVA: 0x0023AE0B File Offset: 0x0023900B
		public bool method_6(SecretExfiltrationPoint x)
		{
			return x.EligibleForPmc;
		}

		// Token: 0x06011ED8 RID: 73432 RVA: 0x0023AE13 File Offset: 0x00239013
		public bool method_7(SecretExfiltrationPoint x)
		{
			return x.EligibleForScav;
		}

		// Token: 0x0400E72D RID: 59181
		public static readonly ExfiltrationControllerClass.Class987 class987_0 = new ExfiltrationControllerClass.Class987();

		// Token: 0x0400E72E RID: 59182
		public static Func<ExfiltrationPoint, bool> func_0;

		// Token: 0x0400E72F RID: 59183
		public static Func<ExfiltrationPoint, bool> func_1;

		// Token: 0x0400E730 RID: 59184
		public static Func<ExfiltrationPoint, bool> func_2;

		// Token: 0x0400E731 RID: 59185
		public static Func<ExfiltrationPoint, bool> func_3;

		// Token: 0x0400E732 RID: 59186
		public static Func<ExfiltrationPoint, bool> func_4;

		// Token: 0x0400E733 RID: 59187
		public static Func<ExfiltrationPoint, bool> func_5;

		// Token: 0x0400E734 RID: 59188
		public static Func<SecretExfiltrationPoint, bool> func_6;

		// Token: 0x0400E735 RID: 59189
		public static Func<SecretExfiltrationPoint, bool> func_7;
	}

	// Token: 0x02002815 RID: 10261
	[CompilerGenerated]
	public class Class988
	{
		// Token: 0x06011EDA RID: 73434 RVA: 0x0023AE23 File Offset: 0x00239023
		public bool method_0(LocationExitClass x)
		{
			return this.exitName == x.Name;
		}

		// Token: 0x0400E736 RID: 59190
		public string exitName;
	}

	// Token: 0x02002816 RID: 10262
	[CompilerGenerated]
	public class Class989
	{
		// Token: 0x06011EDC RID: 73436 RVA: 0x0023AE3E File Offset: 0x0023903E
		public bool method_0(GClass1432 x)
		{
			return this.exitName == x.Name;
		}

		// Token: 0x0400E737 RID: 59191
		public string exitName;
	}

	// Token: 0x02002817 RID: 10263
	[CompilerGenerated]
	public class Class990
	{
		// Token: 0x06011EDE RID: 73438 RVA: 0x0023AE59 File Offset: 0x00239059
		public bool method_0(ExfiltrationPoint x)
		{
			return x != null && x.EligibleEntryPoints.Contains(this.entryPointName);
		}

		// Token: 0x0400E738 RID: 59192
		public string entryPointName;
	}

	// Token: 0x02002818 RID: 10264
	[CompilerGenerated]
	public class Class991
	{
		// Token: 0x06011EE0 RID: 73440 RVA: 0x0023AE7F File Offset: 0x0023907F
		public bool method_0(ExfiltrationPoint x)
		{
			return x.Settings.Name == this.name;
		}

		// Token: 0x0400E739 RID: 59193
		public string name;
	}

	// Token: 0x02002819 RID: 10265
	[CompilerGenerated]
	public class Class992
	{
		// Token: 0x06011EE2 RID: 73442 RVA: 0x0023AE9F File Offset: 0x0023909F
		public bool method_0(ExfiltrationPoint x)
		{
			return x.Settings.Name == this.name;
		}

		// Token: 0x06011EE3 RID: 73443 RVA: 0x0023AEB7 File Offset: 0x002390B7
		public bool method_1(ScavExfiltrationPoint x)
		{
			return x.Settings.Name == this.name;
		}

		// Token: 0x06011EE4 RID: 73444 RVA: 0x0023AECF File Offset: 0x002390CF
		public bool method_2(SecretExfiltrationPoint x)
		{
			return x.Settings.Name == this.name;
		}

		// Token: 0x0400E73A RID: 59194
		public string name;
	}

	// Token: 0x0200281A RID: 10266
	[CompilerGenerated]
	public class Class993
	{
		// Token: 0x06011EE6 RID: 73446 RVA: 0x0023AEEF File Offset: 0x002390EF
		public float method_0(ScavExfiltrationPoint x)
		{
			return Vector3.Distance(this.position, x.transform.position);
		}

		// Token: 0x0400E73B RID: 59195
		public Vector3 position;
	}
}
