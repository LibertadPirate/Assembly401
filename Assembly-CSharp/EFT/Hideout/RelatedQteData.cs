using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UI.Hideout;

namespace EFT.Hideout
{
	// Token: 0x02001441 RID: 5185
	[Serializable]
	public class RelatedQteData
	{
		// Token: 0x0600A668 RID: 42600 RVA: 0x004F4B00 File Offset: 0x004F2D00
		public void UpdateBackend(QteData[] backendQteData)
		{
			if (backendQteData.IsNullOrEmpty<QteData>())
			{
				return;
			}
			for (int i = 0; i < backendQteData.Length; i++)
			{
				QteHandleData item = new QteHandleData(backendQteData[i]);
				this.Data.Add(item);
			}
		}

		// Token: 0x0600A669 RID: 42601 RVA: 0x004F4B3C File Offset: 0x004F2D3C
		public void UpdateClient(RelatedQteData backendQteData)
		{
			if (backendQteData.Data.IsNullOrEmpty<QteHandleData>())
			{
				return;
			}
			foreach (QteHandleData qteHandleData in backendQteData.Data)
			{
				RelatedQteData.Class2004 @class = new RelatedQteData.Class2004();
				@class.type = qteHandleData.Type;
				QteHandleData qteHandleData2 = this.Data.FirstOrDefault(new Func<QteHandleData, bool>(@class.method_0));
				if (qteHandleData2 == null)
				{
					throw new Exception(string.Format("There is no client data for backend data. Type {0}", @class.type));
				}
				qteHandleData2.Update(qteHandleData);
			}
		}

		// Token: 0x040086AB RID: 34475
		public List<QteHandleData> Data = new List<QteHandleData>();

		// Token: 0x02002E0D RID: 11789
		[CompilerGenerated]
		public class Class2004
		{
			// Token: 0x0601356C RID: 79212 RVA: 0x0024A0E9 File Offset: 0x002482E9
			public bool method_0(QteHandleData d)
			{
				return d.Type == this.type;
			}

			// Token: 0x04010020 RID: 65568
			public QteData.EQteActivityType type;
		}
	}
}
