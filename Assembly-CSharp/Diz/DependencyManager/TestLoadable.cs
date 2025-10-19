using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Diz.DependencyManager
{
	// Token: 0x02000EC9 RID: 3785
	public class TestLoadable : MonoBehaviour, GInterface161
	{
		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06007486 RID: 29830 RVA: 0x001C6170 File Offset: 0x001C4370
		public BindableStateClass<ELoadState> LoadState
		{
			get
			{
				return this.gclass1643_0;
			}
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06007487 RID: 29831 RVA: 0x001C6178 File Offset: 0x001C4378
		public string Key
		{
			get
			{
				return base.name;
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06007488 RID: 29832 RVA: 0x001C6180 File Offset: 0x001C4380
		public IEnumerable<string> DependencyKeys
		{
			get
			{
				return this.Dependencies.Select(new Func<TestLoadable, string>(TestLoadable.Class1057.class1057_0.method_0));
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06007489 RID: 29833 RVA: 0x001C61AC File Offset: 0x001C43AC
		public float Progress
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600748A RID: 29834 RVA: 0x001C61B3 File Offset: 0x001C43B3
		public void Awake()
		{
			this.method_0();
			this._loadButton.onClick.AddListener(new UnityAction(this.method_1));
		}

		// Token: 0x0600748B RID: 29835 RVA: 0x004540FC File Offset: 0x004522FC
		public void method_0()
		{
			switch (this.gclass1643_0.Value)
			{
			case ELoadState.Loaded:
				this._mainImage.color = Color.green;
				return;
			case ELoadState.Loading:
				this._mainImage.color = Color.yellow;
				return;
			case ELoadState.Unloading:
				break;
			case ELoadState.Unloaded:
				this._mainImage.color = Color.grey;
				return;
			case ELoadState.Failed:
				this._mainImage.color = Color.red;
				break;
			default:
				return;
			}
		}

		// Token: 0x0600748C RID: 29836 RVA: 0x00454174 File Offset: 0x00452374
		public void AddToken(DependencyGraphClass<TestLoadable>.GClass1661 token)
		{
			TestLoadable.Class1058 @class = new TestLoadable.Class1058();
			@class.testLoadable_0 = this;
			@class.tokenButton = UnityEngine.Object.Instantiate<Button>(this._tokenTemplate);
			this.dictionary_0[@class.tokenButton] = token;
			@class.tokenButton.gameObject.SetActive(true);
			@class.tokenButton.transform.SetParent(this._tokensContainer, false);
			@class.tokenButton.onClick.AddListener(new UnityAction(@class.method_0));
		}

		// Token: 0x0600748D RID: 29837 RVA: 0x001C61D7 File Offset: 0x001C43D7
		public void Load()
		{
			base.StartCoroutine(this.Loading());
		}

		// Token: 0x0600748E RID: 29838 RVA: 0x001C61E6 File Offset: 0x001C43E6
		public IEnumerator Load(IProgress<float> progress, CancellationToken ct)
		{
			return this.Loading();
		}

		// Token: 0x0600748F RID: 29839 RVA: 0x001C61EE File Offset: 0x001C43EE
		public IEnumerator Loading()
		{
			TestLoadable.Class1059 @class = new TestLoadable.Class1059(0);
			@class.testLoadable_0 = this;
			return @class;
		}

		// Token: 0x06007490 RID: 29840 RVA: 0x001C61FD File Offset: 0x001C43FD
		public void Unload()
		{
			this.gclass1643_0.Value = ELoadState.Unloaded;
			this.method_0();
		}

		// Token: 0x06007491 RID: 29841 RVA: 0x001C6211 File Offset: 0x001C4411
		public void SetRefCount(int rc)
		{
			this._refCountLabel.text = rc.ToString();
		}

		// Token: 0x06007493 RID: 29843 RVA: 0x001C6245 File Offset: 0x001C4445
		[CompilerGenerated]
		public void method_1()
		{
			this.OnClicked(this);
		}

		// Token: 0x0400645A RID: 25690
		[SerializeField]
		private Button _loadButton;

		// Token: 0x0400645B RID: 25691
		[SerializeField]
		private Image _mainImage;

		// Token: 0x0400645C RID: 25692
		[SerializeField]
		private Text _refCountLabel;

		// Token: 0x0400645D RID: 25693
		[SerializeField]
		private Transform _tokensContainer;

		// Token: 0x0400645E RID: 25694
		[SerializeField]
		private Button _tokenTemplate;

		// Token: 0x0400645F RID: 25695
		private BindableStateClass<ELoadState> gclass1643_0 = new BindableStateClass<ELoadState>(ELoadState.Unloaded, null);

		// Token: 0x04006460 RID: 25696
		public TestLoadable[] Dependencies;

		// Token: 0x04006461 RID: 25697
		public Action<TestLoadable> OnClicked;

		// Token: 0x04006462 RID: 25698
		public Action<TestLoadable> OnRightClicked;

		// Token: 0x04006463 RID: 25699
		private readonly Dictionary<Button, DependencyGraphClass<TestLoadable>.GClass1661> dictionary_0 = new Dictionary<Button, DependencyGraphClass<TestLoadable>.GClass1661>();

		// Token: 0x02002863 RID: 10339
		[CompilerGenerated]
		[Serializable]
		public class Class1057
		{
			// Token: 0x06011FE8 RID: 73704 RVA: 0x0023B911 File Offset: 0x00239B11
			public string method_0(TestLoadable x)
			{
				return x.Key;
			}

			// Token: 0x0400E835 RID: 59445
			public static readonly TestLoadable.Class1057 class1057_0 = new TestLoadable.Class1057();

			// Token: 0x0400E836 RID: 59446
			public static Func<TestLoadable, string> func_0;
		}

		// Token: 0x02002864 RID: 10340
		[CompilerGenerated]
		public class Class1058
		{
			// Token: 0x06011FEA RID: 73706 RVA: 0x0023B921 File Offset: 0x00239B21
			public void method_0()
			{
				this.testLoadable_0.dictionary_0[this.tokenButton].Release();
				UnityEngine.Object.Destroy(this.tokenButton.gameObject);
			}

			// Token: 0x0400E837 RID: 59447
			public TestLoadable testLoadable_0;

			// Token: 0x0400E838 RID: 59448
			public Button tokenButton;
		}
	}
}
