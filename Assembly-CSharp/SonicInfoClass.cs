using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using PlayerIcons;
using UnityEngine;

// Token: 0x020009E4 RID: 2532
public class SonicInfoClass
{
	// Token: 0x060052B4 RID: 21172 RVA: 0x001AF222 File Offset: 0x001AD422
	public SonicInfoClass(PlayerIconCreatorSettings settings)
	{
		this.PlayerIconCreatorSettings_0 = settings;
	}

	// Token: 0x060052B5 RID: 21173 RVA: 0x003D5BAC File Offset: 0x003D3DAC
	public void ChangeMaterials(PlayerBody playerBody)
	{
		for (int i = 0; i < playerBody.MeshTransform.childCount; i++)
		{
			Transform child = playerBody.MeshTransform.GetChild(i);
			MeshType meshType = child.name.Contains("head") ? MeshType.Face : MeshType.Body;
			this.method_0(child, meshType);
		}
		this.method_0(playerBody.PlayerBones.Head.Original, MeshType.Helmet);
		this.method_0(playerBody.PlayerBones.Weapon_Root_Anim, MeshType.Weapon);
	}

	// Token: 0x060052B6 RID: 21174 RVA: 0x003D5C24 File Offset: 0x003D3E24
	public void method_0(Transform child, MeshType meshType)
	{
		SonicInfoClass.Class736 @class = new SonicInfoClass.Class736();
		@class.meshType = meshType;
		MeshMaterialSetting meshMaterialSetting = this.PlayerIconCreatorSettings_0.meshMaterialSettings.FirstOrDefault(new Func<MeshMaterialSetting, bool>(@class.method_0));
		if (!meshMaterialSetting.isChanged)
		{
			return;
		}
		foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>())
		{
			this.List_0.Clear();
			renderer.GetMaterials(this.List_0);
			foreach (Material material in this.List_0)
			{
				material.SetFloat(this.Int_1, meshMaterialSetting.specularityMesh);
				material.SetFloat(this.Int_0, meshMaterialSetting.glossnessMesh);
			}
		}
	}

	// Token: 0x0400492A RID: 18730
	[NonSerialized]
	public int Int_0 = Shader.PropertyToID("_Specularness");

	// Token: 0x0400492B RID: 18731
	[NonSerialized]
	public int Int_1 = Shader.PropertyToID("_Glossness");

	// Token: 0x0400492C RID: 18732
	[NonSerialized]
	public List<Material> List_0 = new List<Material>();

	// Token: 0x0400492D RID: 18733
	[NonSerialized]
	public PlayerIconCreatorSettings PlayerIconCreatorSettings_0;

	// Token: 0x02002637 RID: 9783
	[CompilerGenerated]
	public class Class736
	{
		// Token: 0x060118F2 RID: 71922 RVA: 0x00236BB7 File Offset: 0x00234DB7
		public bool method_0(MeshMaterialSetting m)
		{
			return m.meshType == this.meshType;
		}

		// Token: 0x0400DFB8 RID: 57272
		public MeshType meshType;
	}
}
