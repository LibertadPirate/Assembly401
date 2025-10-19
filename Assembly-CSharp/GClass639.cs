using System;

// Token: 0x02000515 RID: 1301
public class GClass639
{
	// Token: 0x06002ADE RID: 10974 RVA: 0x001932C4 File Offset: 0x001914C4
	public override string ToString()
	{
		return string.Format("CommitHash: '{0}' CommitDate: '{1}' CommitBranch: '{2}' CommitSubject: '{3}'", new object[]
		{
			this.CommitHash,
			this.CommitDate,
			this.CommitBranch,
			this.CommitSubject
		});
	}

	// Token: 0x06002ADF RID: 10975 RVA: 0x001932FF File Offset: 0x001914FF
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.CommitHash);
		writer.WriteDouble(this.CommitDate.ToOADate());
		writer.WriteString(this.CommitSubject);
		writer.WriteString(this.CommitBranch);
	}

	// Token: 0x06002AE0 RID: 10976 RVA: 0x00193336 File Offset: 0x00191536
	public static GClass639 Deserialize(EFTReaderClass reader)
	{
		return new GClass639
		{
			CommitHash = reader.ReadString(),
			CommitDate = DateTime.FromOADate(reader.ReadDouble()),
			CommitSubject = reader.ReadString(),
			CommitBranch = reader.ReadString()
		};
	}

	// Token: 0x04002223 RID: 8739
	public string CommitHash = "8ce8af8a9f1970f44154ebab58a485cc3c794c11";

	// Token: 0x04002224 RID: 8740
	public DateTime CommitDate = DateTime.FromOADate(45931.4843981481);

	// Token: 0x04002225 RID: 8741
	public string CommitSubject = "Merge branch 'bugfixes/EFT-000_patch_unity' into 'master'";

	// Token: 0x04002226 RID: 8742
	public string CommitBranch = "master";
}
