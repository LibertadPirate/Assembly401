using System;
using System.Collections.Generic;

namespace EFT.Hideout
{
	// Token: 0x0200143E RID: 5182
	[Serializable]
	public class RelatedFuelSupply : RelatedData
	{
		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x0600A659 RID: 42585 RVA: 0x001E66E1 File Offset: 0x001E48E1
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Count > 0;
			}
		}

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x0600A65A RID: 42586 RVA: 0x001E66FB File Offset: 0x001E48FB
		public override EPanelType Type
		{
			get
			{
				return EPanelType.FuelSupply;
			}
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x0600A65B RID: 42587 RVA: 0x001E66FE File Offset: 0x001E48FE
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x040086A7 RID: 34471
		public List<HideoutControllerClass> Data = new List<HideoutControllerClass>();
	}
}
