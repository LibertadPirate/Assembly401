using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000799 RID: 1945
public class PreviewMaterialSetter : MonoBehaviour
{
	// Token: 0x060040C9 RID: 16585 RVA: 0x0036DEEC File Offset: 0x0036C0EC
	public void Awake()
	{
		this.method_0();
		this.method_2();
		foreach (KeyValuePair<MeshRenderer, Material[]> keyValuePair in this.dictionary_0)
		{
			this.method_3(keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x060040CA RID: 16586 RVA: 0x0036DF5C File Offset: 0x0036C15C
	public void OnDestroy()
	{
		foreach (KeyValuePair<MeshRenderer, Material[]> keyValuePair in this.dictionary_0)
		{
			keyValuePair.Key.sharedMaterials = keyValuePair.Value;
		}
		this.dictionary_0.Clear();
	}

	// Token: 0x060040CB RID: 16587 RVA: 0x0036DFC8 File Offset: 0x0036C1C8
	public void SetAvailable(bool isAvailable)
	{
		Color value = isAvailable ? this._availableColor : this._unvailableColor;
		Color value2 = isAvailable ? this._availableReflectionColor : this._unvailableReflectionColor;
		this.material_0.SetColor(PreviewMaterialSetter.int_0, value);
		this.material_0.SetColor(PreviewMaterialSetter.int_1, value2);
	}

	// Token: 0x060040CC RID: 16588 RVA: 0x0036E01C File Offset: 0x0036C21C
	public void method_0()
	{
		this.dictionary_0 = new Dictionary<MeshRenderer, Material[]>();
		MeshRenderer[] componentsInChildren = base.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			this.dictionary_0.Add(componentsInChildren[i], this.method_1(componentsInChildren[i]));
		}
	}

	// Token: 0x060040CD RID: 16589 RVA: 0x0036E060 File Offset: 0x0036C260
	public Material[] method_1(MeshRenderer renderer)
	{
		Material[] array = new Material[renderer.sharedMaterials.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = renderer.sharedMaterials[i];
		}
		return array;
	}

	// Token: 0x060040CE RID: 16590 RVA: 0x001A2BCC File Offset: 0x001A0DCC
	public void method_2()
	{
		this.material_0 = new Material(GClass872.Find("p0/Transparent/Reflective/Specular"));
		this.material_0.SetColor(PreviewMaterialSetter.int_0, this._availableColor);
	}

	// Token: 0x060040CF RID: 16591 RVA: 0x0036E098 File Offset: 0x0036C298
	public void method_3(MeshRenderer renderer, Material[] savedMaterials)
	{
		Material[] array = new Material[renderer.sharedMaterials.Length];
		for (int i = 0; i < savedMaterials.Length; i++)
		{
			array[i] = this.material_0;
		}
		renderer.sharedMaterials = array;
	}

	// Token: 0x0400349E RID: 13470
	[SerializeField]
	private Color _availableColor = new Color(0f, 1f, 0f, 0.2f);

	// Token: 0x0400349F RID: 13471
	[SerializeField]
	private Color _availableReflectionColor = new Color(0.25f, 1f, 0.25f, 1f);

	// Token: 0x040034A0 RID: 13472
	[SerializeField]
	private Color _unvailableColor = new Color(1f, 0f, 0f, 0.2f);

	// Token: 0x040034A1 RID: 13473
	[SerializeField]
	private Color _unvailableReflectionColor = new Color(1f, 0.25f, 0.25f, 1f);

	// Token: 0x040034A2 RID: 13474
	private Dictionary<MeshRenderer, Material[]> dictionary_0;

	// Token: 0x040034A3 RID: 13475
	private Material material_0;

	// Token: 0x040034A4 RID: 13476
	private static readonly int int_0 = Shader.PropertyToID("_Color");

	// Token: 0x040034A5 RID: 13477
	private static readonly int int_1 = Shader.PropertyToID("_ReflectColor");
}
