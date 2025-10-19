using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT
{
	// Token: 0x02001206 RID: 4614
	public class ScenesPreset : ScriptableObject
	{
		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x060090C3 RID: 37059 RVA: 0x001D8EB8 File Offset: 0x001D70B8
		public string ActiveSceneName
		{
			get
			{
				return this._activeSceneName;
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x060090C4 RID: 37060 RVA: 0x001D8EC0 File Offset: 0x001D70C0
		public string PresetName
		{
			get
			{
				return base.name.Replace(".ScenesPreset", string.Empty);
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x060090C5 RID: 37061 RVA: 0x001D8ED7 File Offset: 0x001D70D7
		public SceneResourceKey[] ScenesResourceKeys
		{
			get
			{
				return this._scenesResourceKeys.Where(new Func<SceneResourceKey, bool>(this.method_0)).ToArray<SceneResourceKey>();
			}
		}

		// Token: 0x060090C6 RID: 37062 RVA: 0x004AF5C0 File Offset: 0x004AD7C0
		public void DisableServerScenes(bool val)
		{
			this.bool_0 = val;
			for (int i = 0; i < this.ChildPresets.Length; i++)
			{
				this.ChildPresets[i].bool_0 = val;
			}
		}

		// Token: 0x060090C7 RID: 37063 RVA: 0x001D8EF5 File Offset: 0x001D70F5
		public bool method_0(ISceneResource scene)
		{
			return !this.bool_0 || !scene.onlyOffline;
		}

		// Token: 0x060090C8 RID: 37064 RVA: 0x004AF5F8 File Offset: 0x004AD7F8
		public int GetTotalSceneCount()
		{
			return this.ScenesGuids.Where(new Func<ScenesPreset.Guid, bool>(this.method_0)).Count<ScenesPreset.Guid>() + this.ChildPresets.Sum(new Func<ScenesPreset, int>(ScenesPreset.Class1460.class1460_0.method_0));
		}

		// Token: 0x0400794F RID: 31055
		public ScenesPreset.Guid ActiveSceneGuid;

		// Token: 0x04007950 RID: 31056
		public string ServerName;

		// Token: 0x04007951 RID: 31057
		public List<ScenesPreset.Guid> ScenesGuids;

		// Token: 0x04007952 RID: 31058
		private bool bool_0;

		// Token: 0x04007953 RID: 31059
		public ScenesPreset[] ChildPresets;

		// Token: 0x04007954 RID: 31060
		[SerializeField]
		[FormerlySerializedAs("ActiveSceneName")]
		private string _activeSceneName;

		// Token: 0x04007955 RID: 31061
		[SerializeField]
		[FormerlySerializedAs("ScenesResourceKeys")]
		private List<SceneResourceKey> _scenesResourceKeys;

		// Token: 0x02002A8B RID: 10891
		[Serializable]
		public class Guid : ISceneResource
		{
			// Token: 0x17003005 RID: 12293
			// (get) Token: 0x06012A56 RID: 76374 RVA: 0x00242E7E File Offset: 0x0024107E
			// (set) Token: 0x06012A57 RID: 76375 RVA: 0x00242E86 File Offset: 0x00241086
			public bool onlyOffline
			{
				get
				{
					return this._onlyOffline;
				}
				set
				{
					this._onlyOffline = value;
				}
			}

			// Token: 0x06012A58 RID: 76376 RVA: 0x00242E8F File Offset: 0x0024108F
			public Guid(string guid, bool onlyOffline)
			{
				this.guid = guid;
				this.onlyOffline = onlyOffline;
			}

			// Token: 0x0400F1B4 RID: 61876
			public string guid;

			// Token: 0x0400F1B5 RID: 61877
			[SerializeField]
			public bool _onlyOffline;
		}

		// Token: 0x02002A8C RID: 10892
		[CompilerGenerated]
		[Serializable]
		public class Class1460
		{
			// Token: 0x06012A5B RID: 76379 RVA: 0x00242EB9 File Offset: 0x002410B9
			public int method_0(ScenesPreset x)
			{
				return x.GetTotalSceneCount();
			}

			// Token: 0x0400F1B6 RID: 61878
			public static readonly ScenesPreset.Class1460 class1460_0 = new ScenesPreset.Class1460();

			// Token: 0x0400F1B7 RID: 61879
			public static Func<ScenesPreset, int> func_0;
		}
	}
}
