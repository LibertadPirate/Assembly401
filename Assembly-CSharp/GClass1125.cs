using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000A86 RID: 2694
public class GClass1125 : Singleton<GClass1125>
{
	// Token: 0x0600567E RID: 22142 RVA: 0x003DFA54 File Offset: 0x003DDC54
	[CanBeNull]
	public BetterPropagationVolume GetPlayerCurrentPropagationVolume()
	{
		if (this.List_4.Count == 0)
		{
			return null;
		}
		BetterPropagationVolume betterPropagationVolume = this.List_4[0];
		if (!(betterPropagationVolume != null))
		{
			return this.GetVolumeByPosition(CameraClass.Instance.Camera.transform.position);
		}
		return betterPropagationVolume;
	}

	// Token: 0x0600567F RID: 22143 RVA: 0x003DFAA4 File Offset: 0x003DDCA4
	public void AddPlayerCurrentPropagationVolume(BetterPropagationVolume volume)
	{
		if (this.List_4.Contains(volume))
		{
			int index = this.List_4.IndexOf(volume);
			this.List_4.RemoveAt(index);
			this.List_4.Insert(0, volume);
			return;
		}
		this.List_4.Insert(0, volume);
	}

	// Token: 0x06005680 RID: 22144 RVA: 0x001B1FC3 File Offset: 0x001B01C3
	public void RemovePlayerCurrentVolume(BetterPropagationVolume volume)
	{
		if (this.List_4.Contains(volume))
		{
			this.List_4.Remove(volume);
		}
	}

	// Token: 0x06005681 RID: 22145 RVA: 0x001B1FE0 File Offset: 0x001B01E0
	public void RegisterVolume(BetterPropagationVolume volume)
	{
		this.List_0.Add(volume);
		if (volume.IsIsolated)
		{
			this.List_1.Add(volume);
		}
	}

	// Token: 0x06005682 RID: 22146 RVA: 0x001B2002 File Offset: 0x001B0202
	public void RemoveVolume(BetterPropagationVolume volume)
	{
		if (this.List_0 == null)
		{
			return;
		}
		this.List_0.Remove(volume);
		if (volume.IsIsolated)
		{
			this.List_1.Remove(volume);
		}
	}

	// Token: 0x06005683 RID: 22147 RVA: 0x001B202F File Offset: 0x001B022F
	public void RegisterGroup(BetterPropagationGroups group)
	{
		this.BetterPropagationGroups_0 = group;
	}

	// Token: 0x06005684 RID: 22148 RVA: 0x003DFAF4 File Offset: 0x003DDCF4
	public bool IsPlayersInDifferentVolumes(Player listenerPlayer, Player sourcePlayer)
	{
		if (listenerPlayer == null || sourcePlayer == null)
		{
			return false;
		}
		if (listenerPlayer.PointOfView != EPointOfView.FirstPerson)
		{
			return false;
		}
		List<BetterPropagationVolume> propagationVolume = listenerPlayer.GetPropagationVolume();
		List<BetterPropagationVolume> propagationVolume2 = sourcePlayer.GetPropagationVolume();
		return this.method_0(propagationVolume, propagationVolume2);
	}

	// Token: 0x06005685 RID: 22149 RVA: 0x003DFB2C File Offset: 0x003DDD2C
	public bool method_0(List<BetterPropagationVolume> listenerVolumes, List<BetterPropagationVolume> sourceVolumes)
	{
		if (listenerVolumes.Count == 0 && sourceVolumes.Count == 0)
		{
			return false;
		}
		if (listenerVolumes.Count != 0 && sourceVolumes.Count != 0)
		{
			for (int i = 0; i < listenerVolumes.Count; i++)
			{
				for (int j = 0; j < sourceVolumes.Count; j++)
				{
					if (listenerVolumes[i] == sourceVolumes[j])
					{
						return false;
					}
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x06005686 RID: 22150 RVA: 0x003DFB98 File Offset: 0x003DDD98
	public bool IsPositionsInDifferentVolume(Vector3 firstPos, Vector3 secondPos)
	{
		GClass1125.Class788 @class = new GClass1125.Class788();
		@class.firstPos = firstPos;
		@class.secondPos = secondPos;
		return this.List_0.Any(new Func<BetterPropagationVolume, bool>(@class.method_0));
	}

	// Token: 0x06005687 RID: 22151 RVA: 0x003DFBD0 File Offset: 0x003DDDD0
	public bool IsPlayerAndSourceInSameVolume(Vector3 sourcePos)
	{
		BetterPropagationVolume playerCurrentPropagationVolume = this.GetPlayerCurrentPropagationVolume();
		BetterPropagationVolume volumeByPosition = this.GetVolumeByPosition(sourcePos);
		return playerCurrentPropagationVolume == volumeByPosition;
	}

	// Token: 0x06005688 RID: 22152 RVA: 0x003DFBF0 File Offset: 0x003DDDF0
	[CanBeNull]
	public BetterPropagationVolume GetVolumeByPosition(Vector3 position)
	{
		BetterPropagationVolume playerCurrentPropagationVolume = this.GetPlayerCurrentPropagationVolume();
		if (playerCurrentPropagationVolume != null && playerCurrentPropagationVolume.Collider.ContainsPoint(position))
		{
			return playerCurrentPropagationVolume;
		}
		foreach (BetterPropagationVolume betterPropagationVolume in this.List_0)
		{
			try
			{
				if (betterPropagationVolume.Collider.ContainsPoint(position))
				{
					goto IL_64;
				}
			}
			catch (Exception)
			{
				this.method_4("GetVolumeByPosition", betterPropagationVolume, position);
			}
			continue;
			IL_64:
			return betterPropagationVolume;
		}
		return null;
	}

	// Token: 0x06005689 RID: 22153 RVA: 0x003DFC94 File Offset: 0x003DDE94
	public List<BetterPropagationVolume> GetVolumesByPosition(Vector3 position)
	{
		if (this.BetterPropagationGroups_0 != null)
		{
			this.BetterPropagationGroups_0.GetVolumes(position, this.List_2);
			return this.List_2;
		}
		this.List_2.Clear();
		foreach (BetterPropagationVolume betterPropagationVolume in this.List_0)
		{
			try
			{
				if (!betterPropagationVolume.Collider.ContainsPoint(position))
				{
					continue;
				}
			}
			catch (Exception)
			{
				this.method_4("GetVolumeByPosition", betterPropagationVolume, position);
				continue;
			}
			if (betterPropagationVolume.MutuallyExclusive)
			{
				this.List_2.Clear();
				this.List_2.Add(betterPropagationVolume);
				return this.List_2;
			}
			this.List_2.Add(betterPropagationVolume);
		}
		return this.List_2;
	}

	// Token: 0x0600568A RID: 22154 RVA: 0x003DFD80 File Offset: 0x003DDF80
	public void method_1(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
	{
		foreach (BetterPropagationVolume betterPropagationVolume in volumesBuffer)
		{
			try
			{
				if (betterPropagationVolume.Collider.ContainsPoint(position))
				{
					this.List_3.Add(betterPropagationVolume);
				}
			}
			catch (Exception)
			{
				this.method_4("volumes", betterPropagationVolume, position);
				continue;
			}
			this.method_2(position, betterPropagationVolume);
		}
	}

	// Token: 0x0600568B RID: 22155 RVA: 0x003DFE08 File Offset: 0x003DE008
	public void method_2(Vector3 position, BetterPropagationVolume propagationVolume)
	{
		foreach (VolumeConnection volumeConnection in propagationVolume.Connections)
		{
			try
			{
				if (volumeConnection.Volume.Collider.ContainsPoint(position))
				{
					this.List_3.Add(volumeConnection.Volume);
				}
			}
			catch (Exception)
			{
				this.method_4("connections", volumeConnection.Volume, position);
			}
		}
	}

	// Token: 0x0600568C RID: 22156 RVA: 0x003DFE9C File Offset: 0x003DE09C
	public void method_3(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
	{
		foreach (BetterPropagationVolume betterPropagationVolume in volumesBuffer)
		{
			try
			{
				if (!betterPropagationVolume.Collider.ContainsPoint(position))
				{
					continue;
				}
			}
			catch (Exception)
			{
				this.method_4("isolatedVolumes", betterPropagationVolume, position);
			}
			if (!this.List_3.Contains(betterPropagationVolume))
			{
				this.List_3.Add(betterPropagationVolume);
			}
		}
	}

	// Token: 0x0600568D RID: 22157 RVA: 0x003DFF2C File Offset: 0x003DE12C
	public List<BetterPropagationVolume> GetAdjustedAndIsolatedVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
	{
		this.List_3.Clear();
		this.method_1(position, volumesBuffer);
		if (this.BetterPropagationGroups_0 != null)
		{
			return this.BetterPropagationGroups_0.GetIsolatedVolumes(position, this.List_3);
		}
		this.method_3(position, this.List_1);
		return this.List_3;
	}

	// Token: 0x0600568E RID: 22158 RVA: 0x001B2038 File Offset: 0x001B0238
	public List<BetterPropagationVolume> GetIsolatedVolumes()
	{
		return this.List_1;
	}

	// Token: 0x0600568F RID: 22159 RVA: 0x003DFF80 File Offset: 0x003DE180
	public void method_4(string errorCaption, BetterPropagationVolume vol, Vector3 position)
	{
		if (GClass1125.Bool_0)
		{
			return;
		}
		GClass1125.Bool_0 = true;
		if (vol == null)
		{
			string text = "_volumes: " + string.Join("\n", this.List_0.Select(new Func<BetterPropagationVolume, string>(GClass1125.Class787.class787_0.method_0)).ToArray<string>());
			text = text + "_isolatedVolumes: " + string.Join("\n", this.List_1.Select(new Func<BetterPropagationVolume, string>(GClass1125.Class787.class787_0.method_1)).ToArray<string>());
			Debug.LogErrorFormat("Error.Collider.ContainsPoint.{0} vol is null in position {1}, volumes {2}", new object[]
			{
				errorCaption,
				position,
				text
			});
			return;
		}
		Debug.LogErrorFormat("Error.Collider.ContainsPoint.{0} vol.name {1} position {2} box is null {3} box.name {4}", new object[]
		{
			errorCaption,
			vol.name,
			position,
			vol.Collider == null,
			(vol.Collider == null) ? string.Empty : vol.Collider.name
		});
	}

	// Token: 0x04004C25 RID: 19493
	[NonSerialized]
	public List<BetterPropagationVolume> List_0 = new List<BetterPropagationVolume>();

	// Token: 0x04004C26 RID: 19494
	[NonSerialized]
	public List<BetterPropagationVolume> List_1 = new List<BetterPropagationVolume>();

	// Token: 0x04004C27 RID: 19495
	[NonSerialized]
	public List<BetterPropagationVolume> List_2 = new List<BetterPropagationVolume>(50);

	// Token: 0x04004C28 RID: 19496
	[NonSerialized]
	public List<BetterPropagationVolume> List_3 = new List<BetterPropagationVolume>(50);

	// Token: 0x04004C29 RID: 19497
	[NonSerialized]
	public List<BetterPropagationVolume> List_4 = new List<BetterPropagationVolume>(50);

	// Token: 0x04004C2A RID: 19498
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x04004C2B RID: 19499
	[NonSerialized]
	public BetterPropagationGroups BetterPropagationGroups_0;

	// Token: 0x02002698 RID: 9880
	[CompilerGenerated]
	[Serializable]
	public class Class787
	{
		// Token: 0x06011A0A RID: 72202 RVA: 0x00237775 File Offset: 0x00235975
		public string method_0(BetterPropagationVolume x)
		{
			if (!(x == null))
			{
				return x.name;
			}
			return "null";
		}

		// Token: 0x06011A0B RID: 72203 RVA: 0x0023778C File Offset: 0x0023598C
		public string method_1(BetterPropagationVolume x)
		{
			if (!(x == null))
			{
				return x.name;
			}
			return "null";
		}

		// Token: 0x0400E163 RID: 57699
		public static readonly GClass1125.Class787 class787_0 = new GClass1125.Class787();

		// Token: 0x0400E164 RID: 57700
		public static Func<BetterPropagationVolume, string> func_0;

		// Token: 0x0400E165 RID: 57701
		public static Func<BetterPropagationVolume, string> func_1;
	}

	// Token: 0x02002699 RID: 9881
	[CompilerGenerated]
	public class Class788
	{
		// Token: 0x06011A0D RID: 72205 RVA: 0x002377AB File Offset: 0x002359AB
		public bool method_0(BetterPropagationVolume volume)
		{
			return volume.Collider.ContainsPoint(this.firstPos) && !volume.Collider.ContainsPoint(this.secondPos);
		}

		// Token: 0x0400E166 RID: 57702
		public Vector3 firstPos;

		// Token: 0x0400E167 RID: 57703
		public Vector3 secondPos;
	}
}
