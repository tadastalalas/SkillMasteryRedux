using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace SkillMasteryRedux.UI;

// SMR-FEATURE: Skill limit marker on the character screen skill bar | gate: setting:ShowSkillLimit
// One more of the lines vanilla draws at 50, 100, 150 …: PerkSelectionBarWidget itself puts every line at its SkillValue.
// Bound to SkillVMMixin. The number stands above the bar, in the orange of the hero list markers.
[PrefabExtension("CharacterDeveloper", "descendant::Widget[@Id='SeperatorContainer']/Children/*[last()]")]
internal sealed class SkillLimitMarkerPrefab : PrefabExtensionInsertPatch
{
    public override InsertType Type => InsertType.Append;

    [PrefabExtensionText]
    public string Text => """
        <CharacterDeveloperSkillVerticalSeperatorWidget WidthSizePolicy="Fixed" HeightSizePolicy="StretchToParent" SuggestedWidth="3" Sprite="BlankWhiteSquare" Color="#F2A03DFF" SkillValue="@SmrSkillLimitLevel" IsVisible="@SmrIsSkillLimitVisible">
          <Children>
            <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="60" SuggestedHeight="26" HorizontalAlignment="Center" VerticalAlignment="Top" PositionYOffset="-26" Brush="CharacterDeveloper.CurrentSkill.Value.Text" Brush.FontSize="22" Brush.FontColor="#F2A03DFF" IntText="@SmrSkillLimitLevel" />
          </Children>
        </CharacterDeveloperSkillVerticalSeperatorWidget>
        """;
}
