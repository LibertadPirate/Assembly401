using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AnimationSystem.RootMotionTable
{
	// Token: 0x02000D77 RID: 3447
	[CreateAssetMenu]
	public class RootMotionBlendTable : ScriptableObject, GInterface135
	{
		// Token: 0x060069E6 RID: 27110 RVA: 0x0042C628 File Offset: 0x0042A828
		public void LoadNodes()
		{
			if (this._loadedNodes != null)
			{
				return;
			}
			this._loadedNodes = new Dictionary<int, GClass1448>();
			using (MemoryStream memoryStream = new MemoryStream(this.GeneratedData.bytes))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
					{
						binaryReader.ReadString();
						int key = binaryReader.ReadInt32();
						GClass1448 value = GClass1451.DeserializeNode(binaryReader, this);
						this._loadedNodes.Add(key, value);
					}
				}
			}
			UnityEngine.Object.Destroy(this.GeneratedData);
			this.GeneratedData = null;
		}

		// Token: 0x060069E7 RID: 27111 RVA: 0x0042C6E4 File Offset: 0x0042A8E4
		public bool IsValidStateToStoreRotation(string stateName)
		{
			foreach (string b in this.StoreRotationStatesWhitelist)
			{
				if (string.Equals(stateName, b))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060069E8 RID: 27112 RVA: 0x0042C744 File Offset: 0x0042A944
		public bool IsValidClipForCurvesDP(string clipName)
		{
			using (List<string>.Enumerator enumerator = this.UsingCurvesForDPClipNames.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (string.Equals(enumerator.Current, clipName))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060069E9 RID: 27113 RVA: 0x0042C7A0 File Offset: 0x0042A9A0
		public RootMotionBlendTable.ParameterSettings GetParameter(int paramHash)
		{
			for (int i = 0; i < this.Parameters.Count; i++)
			{
				if (Animator.StringToHash(this.Parameters[i].ParamName) == paramHash)
				{
					return this.Parameters[i];
				}
			}
			return null;
		}

		// Token: 0x060069EA RID: 27114 RVA: 0x0042C7EC File Offset: 0x0042A9EC
		public RootMotionBlendTable.ParameterSettings GetParameter(string paramName)
		{
			for (int i = 0; i < this.Parameters.Count; i++)
			{
				if (this.Parameters[i].ParamName.Equals(paramName))
				{
					return this.Parameters[i];
				}
			}
			return null;
		}

		// Token: 0x04005D30 RID: 23856
		public TextAsset GeneratedData;

		// Token: 0x04005D31 RID: 23857
		public string AnimatorPath;

		// Token: 0x04005D32 RID: 23858
		public string ClipsKeeperPath;

		// Token: 0x04005D33 RID: 23859
		public string RootBoneName;

		// Token: 0x04005D34 RID: 23860
		public List<RootMotionBlendTable.ParameterSettings> Parameters;

		// Token: 0x04005D35 RID: 23861
		public List<string> StoreRotationStatesWhitelist;

		// Token: 0x04005D36 RID: 23862
		public List<string> UsingCurvesForDPClipNames;

		// Token: 0x04005D37 RID: 23863
		[NonSerialized]
		public Dictionary<int, GClass1448> _loadedNodes;

		// Token: 0x02002787 RID: 10119
		[Serializable]
		public class ParameterSettings
		{
			// Token: 0x17002E74 RID: 11892
			// (get) Token: 0x06011CBE RID: 72894 RVA: 0x0023944F File Offset: 0x0023764F
			public float Range
			{
				get
				{
					return Mathf.Abs(this.MaxValue - this.MinValue);
				}
			}

			// Token: 0x17002E75 RID: 11893
			// (get) Token: 0x06011CBF RID: 72895 RVA: 0x00239463 File Offset: 0x00237663
			public int TotalSteps
			{
				get
				{
					this.CachedTotalSteps = Mathf.CeilToInt(this.Range / this.StepDensity) + 1;
					return this.CachedTotalSteps;
				}
			}

			// Token: 0x06011CC0 RID: 72896 RVA: 0x00239485 File Offset: 0x00237685
			public float GetValue(int step)
			{
				return this.MinValue + (float)step * this.StepDensity;
			}

			// Token: 0x06011CC1 RID: 72897 RVA: 0x00673880 File Offset: 0x00671A80
			public void GetStep(out int indexA, out int indexB, out float t, float value)
			{
				indexA = 0;
				indexB = 0;
				t = 0f;
				if (value < this.MinValue)
				{
					value = this.MinValue;
				}
				else if (value > this.MaxValue)
				{
					value = this.MaxValue;
				}
				int totalSteps = this.TotalSteps;
				if (totalSteps == 1)
				{
					return;
				}
				indexA = (int)Math.Floor((double)((value - this.MinValue) / this.StepDensity));
				if (indexA >= totalSteps)
				{
					indexA = totalSteps - 1;
					indexB = totalSteps - 1;
				}
				t = (value - (this.MinValue + (float)indexA * this.StepDensity)) / this.StepDensity;
				indexB = ((indexA + 1 < totalSteps) ? (indexA + 1) : indexA);
			}

			// Token: 0x0400E583 RID: 58755
			public string ParamName;

			// Token: 0x0400E584 RID: 58756
			public float MinValue;

			// Token: 0x0400E585 RID: 58757
			public float MaxValue;

			// Token: 0x0400E586 RID: 58758
			public float StepDensity;

			// Token: 0x0400E587 RID: 58759
			[NonSerialized]
			public int CachedTotalSteps;
		}

		// Token: 0x02002788 RID: 10120
		[Serializable]
		public struct ParameterRelatedCurve
		{
			// Token: 0x0400E588 RID: 58760
			public AnimationCurve curve;

			// Token: 0x0400E589 RID: 58761
			public int parameterHash;
		}
	}
}
