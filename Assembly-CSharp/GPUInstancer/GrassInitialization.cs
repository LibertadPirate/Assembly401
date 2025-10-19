using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C76 RID: 3190
	public class GrassInitialization : MonoBehaviour
	{
		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060062DA RID: 25306 RVA: 0x001B9C8E File Offset: 0x001B7E8E
		public static string String_0
		{
			get
			{
				return Application.streamingAssetsPath + "/Grass/";
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060062DB RID: 25307 RVA: 0x001B9C9F File Offset: 0x001B7E9F
		public string String_1
		{
			get
			{
				return GrassInitialization.String_0 + this.FileName;
			}
		}

		// Token: 0x060062DC RID: 25308 RVA: 0x00415EAC File Offset: 0x004140AC
		public void Awake()
		{
			byte[] array = File.ReadAllBytes(this.String_1);
			GStruct115 gstruct = new GStruct115
			{
				bytes = array
			};
			int num = Marshal.SizeOf(typeof(GStruct116));
			int num2 = array.Length / num;
			int[] array2 = new int[num2];
			Matrix4x4[] array3 = new Matrix4x4[num2];
			for (int i = 0; i < num2; i++)
			{
				array3[i] = gstruct.prefabs[i].matrix;
				array2[i] = gstruct.prefabs[i].arrayIndex;
			}
			this.prefab.prefabPrototype.enableRuntimeModifications = true;
			foreach (GPUInstancerPrefabManager gpuinstancerPrefabManager in base.gameObject.GetComponents<GPUInstancerPrefabManager>())
			{
				gpuinstancerPrefabManager.SetColorBuffers(this.DryColor, this.HealthyColor);
				GClass1257.InitializeWithMatrix4x4Array(gpuinstancerPrefabManager, this.prefab.prefabPrototype, array3);
				GClass1257.SetInstanceCount(gpuinstancerPrefabManager, this.prefab.prefabPrototype, num2);
				GClass1257.DefineAndAddVariationFromArray<int>(gpuinstancerPrefabManager, this.prefab.prefabPrototype, "_ArrayIndexBuffer", array2);
			}
		}

		// Token: 0x060062DD RID: 25309 RVA: 0x00415FC4 File Offset: 0x004141C4
		public void method_0(ESeason season)
		{
			byte[] array = File.ReadAllBytes(this.String_1);
			GStruct115 gstruct = new GStruct115
			{
				bytes = array
			};
			int num = Marshal.SizeOf(typeof(GStruct116));
			int num2 = array.Length / num;
			int[] array2 = new int[num2];
			Matrix4x4[] array3 = new Matrix4x4[num2];
			for (int i = 0; i < num2; i++)
			{
				array3[i] = gstruct.prefabs[i].matrix;
				array2[i] = gstruct.prefabs[i].arrayIndex;
			}
			this.prefab.prefabPrototype.enableRuntimeModifications = true;
			GPUInstancerPrefabManager[] components = base.gameObject.GetComponents<GPUInstancerPrefabManager>();
			List<Color> dryColor = this.DryColor;
			List<Color> healthyColor = this.HealthyColor;
			switch (season)
			{
			case ESeason.Summer:
				break;
			case ESeason.Autumn:
			case ESeason.Spring:
			case ESeason.AutumnLate:
				healthyColor = (dryColor = this.SeasonsColors);
				break;
			case ESeason.Winter:
			case ESeason.SpringEarly:
				healthyColor = (dryColor = this.WinterColors);
				break;
			default:
				throw new ArgumentOutOfRangeException("season", season, null);
			}
			foreach (GPUInstancerPrefabManager gpuinstancerPrefabManager in components)
			{
				gpuinstancerPrefabManager.GeneratePrototypesForWinter();
				gpuinstancerPrefabManager.InitializeRuntimeDataAndBuffers(true);
				gpuinstancerPrefabManager.SetColorBuffers(dryColor, healthyColor);
				GClass1257.InitializeWithMatrix4x4Array(gpuinstancerPrefabManager, this.prefab.prefabPrototype, array3);
				GClass1257.SetInstanceCount(gpuinstancerPrefabManager, this.prefab.prefabPrototype, num2);
				GClass1257.DefineAndAddVariationFromArray<int>(gpuinstancerPrefabManager, this.prefab.prefabPrototype, "_ArrayIndexBuffer", array2);
			}
		}

		// Token: 0x0400580A RID: 22538
		[SerializeField]
		private Transform GrassParent;

		// Token: 0x0400580B RID: 22539
		[SerializeField]
		private GPUInstancerPrefab prefab;

		// Token: 0x0400580C RID: 22540
		[SerializeField]
		private List<GameObject> PrefabList = new List<GameObject>();

		// Token: 0x0400580D RID: 22541
		[SerializeField]
		private List<Color> DryColor = new List<Color>();

		// Token: 0x0400580E RID: 22542
		[SerializeField]
		private List<Color> HealthyColor = new List<Color>();

		// Token: 0x0400580F RID: 22543
		[SerializeField]
		private List<Color> WinterColors = new List<Color>();

		// Token: 0x04005810 RID: 22544
		[SerializeField]
		private List<Color> SeasonsColors = new List<Color>();

		// Token: 0x04005811 RID: 22545
		[SerializeField]
		private string FileName = "CityGrassPrefabs.pcl";

		// Token: 0x04005812 RID: 22546
		private const string string_0 = "_ArrayIndexBuffer";
	}
}
