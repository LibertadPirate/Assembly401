using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000568 RID: 1384
[CreateAssetMenu]
public class EFTBackendSettings : ScriptableObject
{
	// Token: 0x1700079D RID: 1949
	// (get) Token: 0x06002CBC RID: 11452 RVA: 0x00194762 File Offset: 0x00192962
	public string String_0
	{
		get
		{
			return Application.dataPath + "EscapeFromTarkov/selectedBackendUrl-url";
		}
	}

	// Token: 0x1700079E RID: 1950
	// (get) Token: 0x06002CBD RID: 11453 RVA: 0x00194773 File Offset: 0x00192973
	public string String_1
	{
		get
		{
			return Application.dataPath + "EscapeFromTarkov/selectedBackendUrl-label";
		}
	}

	// Token: 0x1700079F RID: 1951
	// (get) Token: 0x06002CBE RID: 11454 RVA: 0x00194784 File Offset: 0x00192984
	public static EFTBackendSettings Instance { get; }

	// Token: 0x170007A0 RID: 1952
	// (get) Token: 0x06002CBF RID: 11455 RVA: 0x0019478B File Offset: 0x0019298B
	// (set) Token: 0x06002CC0 RID: 11456 RVA: 0x00194793 File Offset: 0x00192993
	public string SelectedBackendUrl { get; set; }

	// Token: 0x06002CC1 RID: 11457 RVA: 0x0019479C File Offset: 0x0019299C
	public void Reset()
	{
		this.AvailableUrls = new EFTBackendSettings.BackendUrl[]
		{
			new EFTBackendSettings.BackendUrl("https://prod.escapefromtarkov.com", EFTBackendSettings.EBackendLabel.Development)
		};
		this.SelectedBackendUrl = this.AvailableUrls[0].Url;
	}

	// Token: 0x040023CE RID: 9166
	private const string string_0 = "EFTBackendURLs";

	// Token: 0x040023CF RID: 9167
	private const string string_1 = "EscapeFromTarkov/selectedBackendUrl";

	// Token: 0x040023D0 RID: 9168
	[SerializeField]
	public EFTBackendSettings.BackendUrl[] AvailableUrls = new EFTBackendSettings.BackendUrl[]
	{
		new EFTBackendSettings.BackendUrl("https://prod.escapefromtarkov.com", EFTBackendSettings.EBackendLabel.Development)
	};

	// Token: 0x040023D1 RID: 9169
	[CompilerGenerated]
	private static readonly EFTBackendSettings eftbackendSettings_0;

	// Token: 0x040023D2 RID: 9170
	[CompilerGenerated]
	private string string_2;

	// Token: 0x02002347 RID: 9031
	public enum EBackendLabel
	{
		// Token: 0x0400D3A0 RID: 54176
		Production,
		// Token: 0x0400D3A1 RID: 54177
		Stage,
		// Token: 0x0400D3A2 RID: 54178
		Development,
		// Token: 0x0400D3A3 RID: 54179
		Custom,
		// Token: 0x0400D3A4 RID: 54180
		Unknown
	}

	// Token: 0x02002348 RID: 9032
	[Serializable]
	public struct BackendUrl : IComparable<EFTBackendSettings.BackendUrl>
	{
		// Token: 0x0601105B RID: 69723 RVA: 0x002311EC File Offset: 0x0022F3EC
		public BackendUrl(string url, EFTBackendSettings.EBackendLabel label)
		{
			this.Url = url;
			this.Label = label;
		}

		// Token: 0x0601105C RID: 69724 RVA: 0x002311FC File Offset: 0x0022F3FC
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"Url",
				this.Url,
				"Label",
				this.Label
			});
		}

		// Token: 0x0601105D RID: 69725 RVA: 0x00231235 File Offset: 0x0022F435
		public bool Equals(EFTBackendSettings.BackendUrl other)
		{
			return string.Equals(this.Url, other.Url, StringComparison.Ordinal) && (this.Label == EFTBackendSettings.EBackendLabel.Unknown || other.Label == EFTBackendSettings.EBackendLabel.Unknown || this.Label == other.Label);
		}

		// Token: 0x0601105E RID: 69726 RVA: 0x0064D008 File Offset: 0x0064B208
		public override bool Equals(object obj)
		{
			if (obj is EFTBackendSettings.BackendUrl)
			{
				EFTBackendSettings.BackendUrl other = (EFTBackendSettings.BackendUrl)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0601105F RID: 69727 RVA: 0x0023126F File Offset: 0x0022F46F
		public override int GetHashCode()
		{
			return ((this.Url != null) ? this.Url.GetHashCode() : 0) * 397 ^ (int)this.Label;
		}

		// Token: 0x06011060 RID: 69728 RVA: 0x0064D030 File Offset: 0x0064B230
		public int CompareTo(EFTBackendSettings.BackendUrl other)
		{
			int num = this.Label.CompareTo(other.Label);
			if (num != 0)
			{
				return num;
			}
			return string.Compare(this.Url, other.Url, StringComparison.Ordinal);
		}

		// Token: 0x0400D3A5 RID: 54181
		public string Url;

		// Token: 0x0400D3A6 RID: 54182
		public EFTBackendSettings.EBackendLabel Label;
	}
}
