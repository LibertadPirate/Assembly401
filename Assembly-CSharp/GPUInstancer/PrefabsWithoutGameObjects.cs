using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C34 RID: 3124
	public class PrefabsWithoutGameObjects : MonoBehaviour
	{
		// Token: 0x060060B8 RID: 24760 RVA: 0x00403364 File Offset: 0x00401564
		public void Awake()
		{
			if (this.bufferSize < 1000)
			{
				this.bufferSize = 1000;
			}
			this.matrix4x4_0 = new Matrix4x4[this.bufferSize];
			this.method_3(1000);
			GClass1257.InitializeWithMatrix4x4Array(this.prefabManager, this.prefab.prefabPrototype, this.matrix4x4_0);
			GClass1257.SetInstanceCount(this.prefabManager, this.prefab.prefabPrototype, this.int_0);
			this.vector4_0 = new Vector4[this.bufferSize];
			for (int i = 0; i < this.bufferSize; i++)
			{
				this.vector4_0[i] = UnityEngine.Random.ColorHSV();
			}
			GClass1257.DefineAndAddVariationFromArray<Vector4>(this.prefabManager, this.prefab.prefabPrototype, this.string_0, this.vector4_0);
			this.method_5();
			base.StartCoroutine(this.method_0());
			base.StartCoroutine(this.method_1());
			base.StartCoroutine(this.method_2());
		}

		// Token: 0x060060B9 RID: 24761 RVA: 0x001B8923 File Offset: 0x001B6B23
		public IEnumerator method_0()
		{
			PrefabsWithoutGameObjects.Class870 @class = new PrefabsWithoutGameObjects.Class870(0);
			@class.prefabsWithoutGameObjects_0 = this;
			return @class;
		}

		// Token: 0x060060BA RID: 24762 RVA: 0x001B8932 File Offset: 0x001B6B32
		public IEnumerator method_1()
		{
			PrefabsWithoutGameObjects.Class871 @class = new PrefabsWithoutGameObjects.Class871(0);
			@class.prefabsWithoutGameObjects_0 = this;
			return @class;
		}

		// Token: 0x060060BB RID: 24763 RVA: 0x001B8941 File Offset: 0x001B6B41
		public IEnumerator method_2()
		{
			PrefabsWithoutGameObjects.Class869 @class = new PrefabsWithoutGameObjects.Class869(0);
			@class.prefabsWithoutGameObjects_0 = this;
			return @class;
		}

		// Token: 0x060060BC RID: 24764 RVA: 0x00403464 File Offset: 0x00401664
		public void method_3(int instanceCount)
		{
			int num = this.int_0;
			this.int_0 += instanceCount;
			for (int i = num; i < this.int_0; i++)
			{
				this.matrix4x4_0[i] = Matrix4x4.TRS(UnityEngine.Random.insideUnitSphere * 20f, Quaternion.identity, Vector3.one * UnityEngine.Random.Range(0.5f, 1.5f));
			}
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x004034D4 File Offset: 0x004016D4
		public void method_4(int instanceCount)
		{
			int num = this.int_0;
			this.int_0 -= instanceCount;
			for (int i = this.int_0; i < num; i++)
			{
				this.matrix4x4_0[i] = Matrix4x4.zero;
			}
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x00403518 File Offset: 0x00401718
		public void method_5()
		{
			if (this.int_0 + 1000 > this.bufferSize)
			{
				this.addSphere.interactable = false;
			}
			else
			{
				this.addSphere.interactable = true;
			}
			if (this.int_0 - 1000 < 0)
			{
				this.removeSphere.interactable = false;
			}
			else
			{
				this.removeSphere.interactable = true;
			}
			if (this.int_0 <= 0)
			{
				this.clearSphere.interactable = false;
			}
			else
			{
				this.clearSphere.interactable = true;
			}
			this.sphereCountText.text = "Sphere Count: " + this.int_0.ToString();
		}

		// Token: 0x060060BF RID: 24767 RVA: 0x004035C0 File Offset: 0x004017C0
		public void SetPositionUpdateFrequency(float updateInterval)
		{
			this.float_0 = updateInterval;
			if (this.float_0 <= 0f)
			{
				this.positionUpdateFrequencyText.text = "Updating positions cancelled";
				return;
			}
			this.positionUpdateFrequencyText.text = "Updating positions every " + (1f - this.float_0 + 0.01f).ToString("0.00") + " seconds";
		}

		// Token: 0x060060C0 RID: 24768 RVA: 0x0040362C File Offset: 0x0040182C
		public void SetScaleUpdateFrequency(float updateInterval)
		{
			this.float_1 = updateInterval;
			if (this.float_1 <= 0f)
			{
				this.scaleUpdateFrequencyText.text = "Updating scales cancelled";
				return;
			}
			this.scaleUpdateFrequencyText.text = "Updating scales every " + (1f - this.float_1 + 0.01f).ToString("0.00") + " seconds";
		}

		// Token: 0x060060C1 RID: 24769 RVA: 0x00403698 File Offset: 0x00401898
		public void SetColorUpdateFrequency(float updateInterval)
		{
			this.float_2 = updateInterval;
			if (this.float_2 <= 0f)
			{
				this.colorUpdateFrequencyText.text = "Updating colors cancelled";
				return;
			}
			this.colorUpdateFrequencyText.text = "Updating colors every " + (1f - this.float_2 + 0.01f).ToString("0.00") + " seconds";
		}

		// Token: 0x060060C2 RID: 24770 RVA: 0x00403704 File Offset: 0x00401904
		public void AddSpheres()
		{
			int num = this.int_0;
			this.method_3(1000);
			this.method_5();
			GClass1257.UpdateVisibilityBufferWithMatrix4x4Array(this.prefabManager, this.prefab.prefabPrototype, this.matrix4x4_0, num, num, 1000);
			GClass1257.SetInstanceCount(this.prefabManager, this.prefab.prefabPrototype, this.int_0);
		}

		// Token: 0x060060C3 RID: 24771 RVA: 0x00403768 File Offset: 0x00401968
		public void RemoveSpheres()
		{
			this.method_4(1000);
			this.method_5();
			GClass1257.UpdateVisibilityBufferWithMatrix4x4Array(this.prefabManager, this.prefab.prefabPrototype, this.matrix4x4_0, this.int_0, this.int_0, 1000);
			GClass1257.SetInstanceCount(this.prefabManager, this.prefab.prefabPrototype, this.int_0);
		}

		// Token: 0x060060C4 RID: 24772 RVA: 0x004037D0 File Offset: 0x004019D0
		public void ClearSpheres()
		{
			this.int_0 = 0;
			this.method_5();
			this.matrix4x4_0 = new Matrix4x4[this.bufferSize];
			GClass1257.UpdateVisibilityBufferWithMatrix4x4Array(this.prefabManager, this.prefab.prefabPrototype, this.matrix4x4_0, 0, 0, 0);
			GClass1257.SetInstanceCount(this.prefabManager, this.prefab.prefabPrototype, this.int_0);
		}

		// Token: 0x04005552 RID: 21842
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x04005553 RID: 21843
		public GPUInstancerPrefab prefab;

		// Token: 0x04005554 RID: 21844
		public int bufferSize = 10000;

		// Token: 0x04005555 RID: 21845
		public Button addSphere;

		// Token: 0x04005556 RID: 21846
		public Button removeSphere;

		// Token: 0x04005557 RID: 21847
		public Button clearSphere;

		// Token: 0x04005558 RID: 21848
		public Text sphereCountText;

		// Token: 0x04005559 RID: 21849
		public Text positionUpdateFrequencyText;

		// Token: 0x0400555A RID: 21850
		public Text scaleUpdateFrequencyText;

		// Token: 0x0400555B RID: 21851
		public Text colorUpdateFrequencyText;

		// Token: 0x0400555C RID: 21852
		private Matrix4x4[] matrix4x4_0;

		// Token: 0x0400555D RID: 21853
		private int int_0;

		// Token: 0x0400555E RID: 21854
		private float float_0 = 1f;

		// Token: 0x0400555F RID: 21855
		private float float_1 = 1f;

		// Token: 0x04005560 RID: 21856
		private float float_2 = 1f;

		// Token: 0x04005561 RID: 21857
		private Vector4[] vector4_0;

		// Token: 0x04005562 RID: 21858
		private string string_0 = "colorBuffer";
	}
}
