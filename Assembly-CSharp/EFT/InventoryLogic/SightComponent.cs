using System;
using System.Linq;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018F7 RID: 6391
	public class SightComponent : GClass3379
	{
		// Token: 0x17002030 RID: 8240
		// (get) Token: 0x0600C6F3 RID: 50931 RVA: 0x001FB415 File Offset: 0x001F9615
		public int ScopesCount
		{
			get
			{
				return this.Template.ScopesCount;
			}
		}

		// Token: 0x17002031 RID: 8241
		// (get) Token: 0x0600C6F4 RID: 50932 RVA: 0x001FB422 File Offset: 0x001F9622
		public string CustomAimPlane
		{
			get
			{
				return this.Template.CustomAimPlane;
			}
		}

		// Token: 0x17002032 RID: 8242
		// (get) Token: 0x0600C6F5 RID: 50933 RVA: 0x001FB42F File Offset: 0x001F962F
		public IAdjustableOpticData AdjustableOpticData
		{
			get
			{
				return this.Template;
			}
		}

		// Token: 0x17002033 RID: 8243
		// (get) Token: 0x0600C6F6 RID: 50934 RVA: 0x001FB437 File Offset: 0x001F9637
		// (set) Token: 0x0600C6F7 RID: 50935 RVA: 0x001FB43F File Offset: 0x001F963F
		public int SelectedScopeIndex
		{
			get
			{
				return this.SelectedScope;
			}
			set
			{
				if (this.ScopesCount > 0)
				{
					this.SelectedScope = value % this.ScopesCount;
				}
			}
		}

		// Token: 0x17002034 RID: 8244
		// (get) Token: 0x0600C6F8 RID: 50936 RVA: 0x001FB458 File Offset: 0x001F9658
		// (set) Token: 0x0600C6F9 RID: 50937 RVA: 0x001FB479 File Offset: 0x001F9679
		public int SelectedScopeMode
		{
			get
			{
				if (this.SelectedScope >= this.ScopesSelectedModes.Length)
				{
					return 0;
				}
				return this.ScopesSelectedModes[this.SelectedScope];
			}
			set
			{
				this.ScopesSelectedModes[this.SelectedScope] = value;
				if (this.ScopesSelectedModes[this.SelectedScope] >= this.Template.ModesCount[this.SelectedScope])
				{
					this.ScopesSelectedModes[this.SelectedScope] = 0;
				}
			}
		}

		// Token: 0x0600C6FA RID: 50938 RVA: 0x001FB4B8 File Offset: 0x001F96B8
		public void SetScopeMode(int scopeIndex, int mode)
		{
			if (scopeIndex >= 0 && scopeIndex < this.ScopesSelectedModes.Length)
			{
				this.ScopesSelectedModes[scopeIndex] = mode;
				if (this.ScopesSelectedModes[scopeIndex] >= this.Template.ModesCount[scopeIndex])
				{
					this.ScopesSelectedModes[scopeIndex] = 0;
				}
				return;
			}
		}

		// Token: 0x0600C6FB RID: 50939 RVA: 0x001FB4F3 File Offset: 0x001F96F3
		public int GetScopeModesCount(int scopeIndex)
		{
			return this.Template.ModesCount[scopeIndex];
		}

		// Token: 0x0600C6FC RID: 50940 RVA: 0x001FB502 File Offset: 0x001F9702
		public int[] GetScopeCalibrationDistances(int scopeIndex)
		{
			if (scopeIndex >= 0 && scopeIndex < this.ScopesCount)
			{
				return this.Template.CalibrationDistances[scopeIndex];
			}
			return null;
		}

		// Token: 0x0600C6FD RID: 50941 RVA: 0x001FB520 File Offset: 0x001F9720
		public SightComponent(Item item, GInterface404 template) : base(item)
		{
			this.Template = template;
			this.ScopesSelectedModes = new int[this.Template.ScopesCount];
			this.ScopesCurrentCalibPointIndexes = new int[this.Template.ScopesCount];
		}

		// Token: 0x17002035 RID: 8245
		// (get) Token: 0x0600C6FE RID: 50942 RVA: 0x0054FD6C File Offset: 0x0054DF6C
		public float GetCurrentSensitivity
		{
			get
			{
				float[][] aimSensitivity = this.Template.AimSensitivity;
				if (this.SelectedScope >= aimSensitivity.Length)
				{
					return 1f;
				}
				int selectedScopeMode = this.SelectedScopeMode;
				if (selectedScopeMode < aimSensitivity[this.SelectedScope].Length)
				{
					return aimSensitivity[this.SelectedScope][selectedScopeMode];
				}
				return 1f;
			}
		}

		// Token: 0x0600C6FF RID: 50943 RVA: 0x0054FDBC File Offset: 0x0054DFBC
		public int method_0(int scopeIndex)
		{
			if (scopeIndex >= this.ScopesCurrentCalibPointIndexes.Length)
			{
				return 0;
			}
			int num = this.ScopesCurrentCalibPointIndexes[scopeIndex];
			if (this.HasOpticCalibrationPoints(scopeIndex) && (num < 0 || num >= this.OpticCalibrationPoints[scopeIndex].Length))
			{
				this.ScopesCurrentCalibPointIndexes[scopeIndex] = 0;
			}
			return this.ScopesCurrentCalibPointIndexes[scopeIndex];
		}

		// Token: 0x0600C700 RID: 50944 RVA: 0x001FB55C File Offset: 0x001F975C
		public bool HasOpticCalibrationPoints(int scopeIndex)
		{
			return this.OpticCalibrationPoints != null && this.OpticCalibrationPoints.Length != 0 && this.OpticCalibrationPoints[scopeIndex] != null && this.OpticCalibrationPoints[scopeIndex].Length != 0;
		}

		// Token: 0x0600C701 RID: 50945 RVA: 0x001FB587 File Offset: 0x001F9787
		public void SetScopeCaliabrationPoints(int scopeIndex, Vector3[] points)
		{
			this.OpticCalibrationPoints[scopeIndex] = points;
		}

		// Token: 0x0600C702 RID: 50946 RVA: 0x0054FE0C File Offset: 0x0054E00C
		public Vector3 GetCurrentOpticCalibrationPoint()
		{
			if (!this.HasOpticCalibrationPoints(this.SelectedScope))
			{
				return Vector3.zero;
			}
			int num = this.method_0(this.SelectedScope);
			if (this.OpticCalibrationPoints[this.SelectedScope].Length <= num)
			{
				return Vector3.zero;
			}
			return this.OpticCalibrationPoints[this.SelectedScope][num];
		}

		// Token: 0x0600C703 RID: 50947 RVA: 0x001FB592 File Offset: 0x001F9792
		public void SetSelectedOpticCalibrationPoint(int scope, int index)
		{
			if (!this.HasOpticCalibrationPoints(scope))
			{
				return;
			}
			this.ScopesCurrentCalibPointIndexes[scope] = Mathf.Clamp(index, 0, this.OpticCalibrationPoints[scope].Length - 1);
		}

		// Token: 0x0600C704 RID: 50948 RVA: 0x0054FE68 File Offset: 0x0054E068
		public int GetCurrentOpticCalibrationDistance()
		{
			int[] array = this.Template.CalibrationDistances[this.SelectedScope];
			if (array.Length == 0)
			{
				return 0;
			}
			return array[this.method_0(this.SelectedScope)];
		}

		// Token: 0x0600C705 RID: 50949 RVA: 0x0054FE9C File Offset: 0x0054E09C
		public float GetCurrentOpticZoom()
		{
			float[] array = this.Template.Zooms[this.SelectedScope];
			if (array.Length == 0)
			{
				return 0f;
			}
			return array[this.SelectedScopeMode];
		}

		// Token: 0x0600C706 RID: 50950 RVA: 0x0054FED0 File Offset: 0x0054E0D0
		public float GetMinOpticZoom()
		{
			float[] array = this.Template.Zooms[this.SelectedScope];
			if (array.Length == 0)
			{
				return 0f;
			}
			return array.Min();
		}

		// Token: 0x0600C707 RID: 50951 RVA: 0x0054FF00 File Offset: 0x0054E100
		public float GetMaxOpticZoom()
		{
			float[] array = this.Template.Zooms[this.SelectedScope];
			if (array.Length == 0)
			{
				return 0f;
			}
			return array.Max();
		}

		// Token: 0x0600C708 RID: 50952 RVA: 0x0054FF30 File Offset: 0x0054E130
		public bool HasCurrentZoomGreaterThenOne()
		{
			float[] array = this.Template.Zooms[this.SelectedScope];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] > 1f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C709 RID: 50953 RVA: 0x0054FF6C File Offset: 0x0054E16C
		public bool OpticCalibrationPointUp()
		{
			if (!this.HasOpticCalibrationPoints(this.SelectedScope))
			{
				return false;
			}
			int num = this.ScopesCurrentCalibPointIndexes[this.SelectedScope];
			this.ScopesCurrentCalibPointIndexes[this.SelectedScope]++;
			if (this.ScopesCurrentCalibPointIndexes[this.SelectedScope] >= this.OpticCalibrationPoints[this.SelectedScope].Length)
			{
				this.ScopesCurrentCalibPointIndexes[this.SelectedScope] = this.OpticCalibrationPoints[this.SelectedScope].Length - 1;
			}
			return num != this.ScopesCurrentCalibPointIndexes[this.SelectedScope];
		}

		// Token: 0x0600C70A RID: 50954 RVA: 0x0054FFFC File Offset: 0x0054E1FC
		public bool OpticCalibrationPointDown()
		{
			if (!this.HasOpticCalibrationPoints(this.SelectedScope))
			{
				return false;
			}
			int num = this.ScopesCurrentCalibPointIndexes[this.SelectedScope];
			this.ScopesCurrentCalibPointIndexes[this.SelectedScope]--;
			if (this.ScopesCurrentCalibPointIndexes[this.SelectedScope] <= 0)
			{
				this.ScopesCurrentCalibPointIndexes[this.SelectedScope] = 0;
			}
			return num != this.ScopesCurrentCalibPointIndexes[this.SelectedScope];
		}

		// Token: 0x04009C5F RID: 40031
		public Vector3[][] OpticCalibrationPoints;

		// Token: 0x04009C60 RID: 40032
		[NonSerialized]
		public GInterface404 Template;

		// Token: 0x04009C61 RID: 40033
		[GAttribute25]
		public int[] ScopesCurrentCalibPointIndexes;

		// Token: 0x04009C62 RID: 40034
		[GAttribute25]
		public int[] ScopesSelectedModes;

		// Token: 0x04009C63 RID: 40035
		[GAttribute25]
		public int SelectedScope;

		// Token: 0x04009C64 RID: 40036
		[GAttribute25]
		public float ScopeZoomValue;
	}
}
