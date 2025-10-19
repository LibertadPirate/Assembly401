using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013B0 RID: 5040
	public class HideoutCustomizationItemsInstaller : MonoBehaviour
	{
		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x0600A129 RID: 41257 RVA: 0x001E3359 File Offset: 0x001E1559
		// (set) Token: 0x0600A12A RID: 41258 RVA: 0x001E3361 File Offset: 0x001E1561
		public Dictionary<string, StashItemModelSpawnPoint> SlotsSpawnPoints { get; set; }

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x0600A12B RID: 41259 RVA: 0x001E336A File Offset: 0x001E156A
		// (set) Token: 0x0600A12C RID: 41260 RVA: 0x001E3372 File Offset: 0x001E1572
		public Dictionary<string, HideoutCustomizationItemModelSpawnPoint> AllCustomizationPoints { get; set; }

		// Token: 0x0600A12D RID: 41261 RVA: 0x004E4134 File Offset: 0x004E2334
		public void Init()
		{
			this._wallPlugObject.SetActive(false);
			this._floorPlugObject.SetActive(false);
			this._ceilingPlugObject.SetActive(false);
			this.AllCustomizationPoints = new Dictionary<string, HideoutCustomizationItemModelSpawnPoint>
			{
				{
					EHideoutCustomizationType.Floor.ToString(),
					this._floorPoint
				},
				{
					EHideoutCustomizationType.Wall.ToString(),
					this._wallPoint
				},
				{
					EHideoutCustomizationType.Ceiling.ToString(),
					this._ceilingPoint
				},
				{
					EHideoutCustomizationType.Light.ToString(),
					this._lightingPoint
				},
				{
					EHideoutCustomizationType.ShootingRangeMark.ToString(),
					this._shootingRangeMarkPoint
				}
			};
			foreach (HideoutCustomizationItemModelSpawnPoint hideoutCustomizationItemModelSpawnPoint in this._postersPoints)
			{
				this.AllCustomizationPoints.Add(hideoutCustomizationItemModelSpawnPoint.gameObject.name, hideoutCustomizationItemModelSpawnPoint);
			}
			foreach (HideoutCustomizationItemModelSpawnPoint hideoutCustomizationItemModelSpawnPoint2 in this._statuettesPoint)
			{
				this.AllCustomizationPoints.Add(hideoutCustomizationItemModelSpawnPoint2.gameObject.name, hideoutCustomizationItemModelSpawnPoint2);
			}
			this.SlotsSpawnPoints = new Dictionary<string, StashItemModelSpawnPoint>();
			foreach (HideoutCustomizationItemModelSpawnPoint hideoutCustomizationItemModelSpawnPoint3 in this._postersPoints)
			{
				this.SlotsSpawnPoints.Add(hideoutCustomizationItemModelSpawnPoint3.gameObject.name, hideoutCustomizationItemModelSpawnPoint3);
			}
			foreach (HideoutCustomizationItemModelSpawnPoint hideoutCustomizationItemModelSpawnPoint4 in this._statuettesPoint)
			{
				this.SlotsSpawnPoints.Add(hideoutCustomizationItemModelSpawnPoint4.gameObject.name, hideoutCustomizationItemModelSpawnPoint4);
			}
		}

		// Token: 0x0600A12E RID: 41262 RVA: 0x004E42CC File Offset: 0x004E24CC
		public Transform method_0(EHideoutCustomizationType offerType)
		{
			switch (offerType)
			{
			case EHideoutCustomizationType.Floor:
				return this._floorPoint.transform;
			case EHideoutCustomizationType.Wall:
				return this._wallPoint.transform;
			case EHideoutCustomizationType.Ceiling:
				return this._ceilingPoint.transform;
			default:
				Debug.LogError(string.Format("No spawn point for HideoutCustomizationType: {0}", offerType));
				return null;
			}
		}

		// Token: 0x0600A12F RID: 41263 RVA: 0x004E4328 File Offset: 0x004E2528
		public void SetItem(EHideoutCustomizationType customizationType, StashItemModel itemObject)
		{
			switch (customizationType)
			{
			case EHideoutCustomizationType.Floor:
				this._floorPoint.Clear();
				this._floorPoint.AddItem(itemObject);
				break;
			case EHideoutCustomizationType.Wall:
				this._wallPoint.Clear();
				this._wallPoint.AddItem(itemObject);
				break;
			case EHideoutCustomizationType.Ceiling:
				this._ceilingPoint.Clear();
				this._ceilingPoint.AddItem(itemObject);
				break;
			}
			itemObject.transform.SetParent(this.method_0(customizationType));
			itemObject.transform.position = Vector3.zero;
			itemObject.gameObject.SetActive(true);
		}

		// Token: 0x0600A130 RID: 41264 RVA: 0x004E43C0 File Offset: 0x004E25C0
		public void SetPaperTargetTexture(Texture texture)
		{
			MeshRenderer[] paperTargetsRenderers = this._paperTargetsRenderers;
			for (int i = 0; i < paperTargetsRenderers.Length; i++)
			{
				paperTargetsRenderers[i].material.mainTexture = texture;
			}
		}

		// Token: 0x0400837D RID: 33661
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint _floorPoint;

		// Token: 0x0400837E RID: 33662
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint _wallPoint;

		// Token: 0x0400837F RID: 33663
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint _ceilingPoint;

		// Token: 0x04008380 RID: 33664
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint _lightingPoint;

		// Token: 0x04008381 RID: 33665
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint _shootingRangeMarkPoint;

		// Token: 0x04008382 RID: 33666
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint[] _postersPoints;

		// Token: 0x04008383 RID: 33667
		[SerializeField]
		private HideoutCustomizationItemModelSpawnPoint[] _statuettesPoint;

		// Token: 0x04008384 RID: 33668
		[SerializeField]
		private MeshRenderer[] _paperTargetsRenderers;

		// Token: 0x04008385 RID: 33669
		[Space(10f)]
		[SerializeField]
		private GameObject _wallPlugObject;

		// Token: 0x04008386 RID: 33670
		[SerializeField]
		private GameObject _floorPlugObject;

		// Token: 0x04008387 RID: 33671
		[SerializeField]
		private GameObject _ceilingPlugObject;

		// Token: 0x04008388 RID: 33672
		[CompilerGenerated]
		private Dictionary<string, StashItemModelSpawnPoint> dictionary_0;

		// Token: 0x04008389 RID: 33673
		[CompilerGenerated]
		private Dictionary<string, HideoutCustomizationItemModelSpawnPoint> dictionary_1;
	}
}
