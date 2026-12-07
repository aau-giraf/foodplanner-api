using FluentMigrator;

namespace FoodplannerDataAccessSql.Migrations;

[Migration(20)]
[Tags("FoodPlanner")]
public class AddTTSTable : Migration
{
    public override void Up()
    {
        // Create TTS table 
         Create.Table("tts")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("input_text").AsString(500).NotNullable()
            .WithColumn("audio_data").AsBinary().NotNullable()
            .WithColumn("lang").AsString(2).NotNullable()
            .WithColumn("created_at").AsDate().NotNullable().WithDefaultValue(RawSql.Insert("CURRENT_DATE"))
            .WithColumn("used_at").AsDate().NotNullable().WithDefaultValue(RawSql.Insert("CURRENT_DATE"));

        //create unique constraint between tts input_text and language
        Create.UniqueConstraint("unique_tts_input_text_lang").OnTable("tts").Columns("input_text", "lang");

        // Create index for future cleanup of unused TTS entries
        Create.Index("idx_tts_used_at").OnTable("tts").OnColumn("used_at").Ascending();

        //Checks if input_text is all lowercase and trimmed, if not the database will reject the input
        Execute.Sql("""
        ALTER TABLE tts
        ADD CONSTRAINT check_tts_input_text
        CHECK (
            input_text = LOWER(input_text)
            AND input_text = TRIM(input_text)
            AND input_text = REGEXP_REPLACE(input_text, '[[:space:]]+', ' ', 'g')
            AND input_text <> ''
        );
        """);
    }

    public override void Down()
    {
        Delete.Table("tts");
    }
}
