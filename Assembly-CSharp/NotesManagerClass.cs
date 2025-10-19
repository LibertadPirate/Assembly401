using System;
using System.Collections.Generic;
using System.Linq;
using Diz.Binding;
using Newtonsoft.Json;

// Token: 0x020018AE RID: 6318
public class NotesManagerClass : GInterface144
{
	// Token: 0x17001F7A RID: 8058
	// (get) Token: 0x0600C5A1 RID: 50593 RVA: 0x001FA8E6 File Offset: 0x001F8AE6
	public IReadOnlyList<GClass3107> Notes
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17001F7B RID: 8059
	// (get) Token: 0x0600C5A2 RID: 50594 RVA: 0x001FA8EE File Offset: 0x001F8AEE
	public IBindable<bool> TransactionInProcess
	{
		get
		{
			return this.Gclass1643_0;
		}
	}

	// Token: 0x17001F7C RID: 8060
	// (get) Token: 0x0600C5A3 RID: 50595 RVA: 0x001FA8F6 File Offset: 0x001F8AF6
	public BindableStateClass<bool> Locked
	{
		get
		{
			return this.Gclass1643_0;
		}
	}

	// Token: 0x0600C5A4 RID: 50596 RVA: 0x001FA8FE File Offset: 0x001F8AFE
	public NotesManagerClass(NotesManagerClass.GClass3109 descriptor)
	{
		this.List_0 = descriptor.Notes.ToList<GClass3107>();
	}

	// Token: 0x0600C5A5 RID: 50597 RVA: 0x0054CD6C File Offset: 0x0054AF6C
	public GStruct154<GClass3435> AddNote(GClass3107 note, bool simulate)
	{
		if (this.List_0.Count + 1 > 50)
		{
			return new GClass1522("Cannot add new note: map limit reached");
		}
		note.Time = (float)EFTDateTimeClass.UtcNowUnix;
		if (!simulate)
		{
			this.List_0.Add(note);
		}
		return new GClass3435(this, note);
	}

	// Token: 0x0600C5A6 RID: 50598 RVA: 0x001FA922 File Offset: 0x001F8B22
	public void InsertNote(int index, GClass3107 note)
	{
		this.List_0.Insert(index, note);
	}

	// Token: 0x0600C5A7 RID: 50599 RVA: 0x0054CDC4 File Offset: 0x0054AFC4
	public GStruct154<GClass3436> EditNote(int index, GClass3107 note, bool simulate)
	{
		if (index >= this.List_0.Count)
		{
			return new GClass1522("Cannot edit note: index error");
		}
		GClass3107 gclass = this.List_0[index];
		string text = gclass.Text;
		if (!simulate)
		{
			gclass.CopyFields(note);
		}
		return new GClass3436(this, index, note, gclass, text);
	}

	// Token: 0x0600C5A8 RID: 50600 RVA: 0x0054CE1C File Offset: 0x0054B01C
	public GStruct154<GClass3437> DeleteNote(int index, bool simulate)
	{
		if (index >= this.List_0.Count)
		{
			return new GClass1522("Cannot delete note " + index.ToString());
		}
		GClass3107 deletedNote = this.List_0[index];
		if (!simulate)
		{
			this.List_0.RemoveAt(index);
		}
		return new GClass3437(this, index, deletedNote);
	}

	// Token: 0x0600C5A9 RID: 50601 RVA: 0x001FA931 File Offset: 0x001F8B31
	public void RemoveNote(GClass3107 note)
	{
		this.List_0.Remove(note);
	}

	// Token: 0x04009BCA RID: 39882
	[NonSerialized]
	public List<GClass3107> List_0;

	// Token: 0x04009BCB RID: 39883
	[NonSerialized]
	public BindableStateClass<bool> Gclass1643_0 = new BindableStateClass<bool>();

	// Token: 0x020030D2 RID: 12498
	[GAttribute29]
	public class GClass3109
	{
		// Token: 0x06013DB6 RID: 81334 RVA: 0x0024FA2D File Offset: 0x0024DC2D
		public GClass3109()
		{
		}

		// Token: 0x06013DB7 RID: 81335 RVA: 0x0024FA40 File Offset: 0x0024DC40
		public GClass3109(NotesManagerClass notes)
		{
			this.Notes = notes.List_0.ToArray();
		}

		// Token: 0x0401091A RID: 67866
		[JsonProperty("Notes")]
		public GClass3107[] Notes = Array.Empty<GClass3107>();
	}
}
