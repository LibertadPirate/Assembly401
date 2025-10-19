using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013B8 RID: 5048
	public class HideoutProductionEnvironmentReaction : SerializedMonoBehaviour
	{
		// Token: 0x0600A159 RID: 41305 RVA: 0x004E4670 File Offset: 0x004E2870
		public void OnEnable()
		{
			if (this.areaData_0 == null)
			{
				this.areaData_0 = Singleton<HideoutClass>.Instance.AreaDatas.First(new Func<AreaData, bool>(this.method_7));
			}
			if (this.list_0 == null)
			{
				this.list_0 = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(this.areaData_0);
			}
			foreach (GClass2431 gclass in this.list_0)
			{
				gclass.OnProduceStatusChanged += this.method_1;
			}
			this._hideoutArea.LightLevelChanged += this.method_0;
			this.method_1();
		}

		// Token: 0x0600A15A RID: 41306 RVA: 0x004E4738 File Offset: 0x004E2938
		public void OnDisable()
		{
			this._hideoutArea.LightLevelChanged -= this.method_0;
			foreach (GClass2431 gclass in this.list_0)
			{
				gclass.OnProduceStatusChanged -= this.method_1;
			}
		}

		// Token: 0x0600A15B RID: 41307 RVA: 0x001E350D File Offset: 0x001E170D
		public void method_0()
		{
			this.method_5(this.bool_0);
		}

		// Token: 0x0600A15C RID: 41308 RVA: 0x001E351B File Offset: 0x001E171B
		public void method_1()
		{
			this.bool_0 = this.list_0.Any(new Func<GClass2431, bool>(HideoutProductionEnvironmentReaction.Class1906.class1906_0.method_0));
			this.method_2(this.bool_0);
		}

		// Token: 0x0600A15D RID: 41309 RVA: 0x001E3559 File Offset: 0x001E1759
		public void method_2(bool enable)
		{
			this.method_5(enable);
			this.method_6(enable);
			this.method_3(enable);
			this.method_4(enable);
		}

		// Token: 0x0600A15E RID: 41310 RVA: 0x001E3577 File Offset: 0x001E1777
		public void method_3(bool enable)
		{
			if (this._animator)
			{
				this._animator.SetBool("enable", enable);
			}
		}

		// Token: 0x0600A15F RID: 41311 RVA: 0x004E47AC File Offset: 0x004E29AC
		public void method_4(bool enable)
		{
			foreach (AudioClip sound in enable ? this._audioClipsOnEnable : this._audioClipsOnDisable)
			{
				this._audio.PlayOneShot(sound, false);
			}
		}

		// Token: 0x0600A160 RID: 41312 RVA: 0x004E47EC File Offset: 0x004E29EC
		public void method_5(bool enable)
		{
			foreach (GInterface467 ginterface in this._lights)
			{
				if (enable)
				{
					ginterface.TurnOn();
				}
				else
				{
					ginterface.TurnOff();
				}
			}
		}

		// Token: 0x0600A161 RID: 41313 RVA: 0x004E4824 File Offset: 0x004E2A24
		public void method_6(bool enable)
		{
			GameObject[] objects = this._objects;
			for (int i = 0; i < objects.Length; i++)
			{
				objects[i].SetActive(enable);
			}
		}

		// Token: 0x0600A163 RID: 41315 RVA: 0x001E359F File Offset: 0x001E179F
		[CompilerGenerated]
		public bool method_7(AreaData d)
		{
			return d.Template.Type == this._areaType;
		}

		// Token: 0x0400839E RID: 33694
		[SerializeField]
		private EAreaType _areaType;

		// Token: 0x0400839F RID: 33695
		[SerializeField]
		private HideoutArea _hideoutArea;

		// Token: 0x040083A0 RID: 33696
		[SerializeField]
		private AreaLevelAudio _audio;

		// Token: 0x040083A1 RID: 33697
		[SerializeField]
		private GInterface467[] _lights;

		// Token: 0x040083A2 RID: 33698
		[SerializeField]
		private GameObject[] _objects;

		// Token: 0x040083A3 RID: 33699
		[SerializeField]
		private AudioClip[] _audioClipsOnEnable;

		// Token: 0x040083A4 RID: 33700
		[SerializeField]
		private AudioClip[] _audioClipsOnDisable;

		// Token: 0x040083A5 RID: 33701
		[SerializeField]
		private Animator _animator;

		// Token: 0x040083A6 RID: 33702
		private AreaData areaData_0;

		// Token: 0x040083A7 RID: 33703
		private List<GClass2431> list_0;

		// Token: 0x040083A8 RID: 33704
		private bool bool_0;

		// Token: 0x02002D64 RID: 11620
		[CompilerGenerated]
		[Serializable]
		public class Class1906
		{
			// Token: 0x06013370 RID: 78704 RVA: 0x0024895E File Offset: 0x00246B5E
			public bool method_0(GClass2431 p)
			{
				return p.ProducingItems.Count > 0;
			}

			// Token: 0x0400FD85 RID: 64901
			public static readonly HideoutProductionEnvironmentReaction.Class1906 class1906_0 = new HideoutProductionEnvironmentReaction.Class1906();

			// Token: 0x0400FD86 RID: 64902
			public static Func<GClass2431, bool> func_0;
		}
	}
}
