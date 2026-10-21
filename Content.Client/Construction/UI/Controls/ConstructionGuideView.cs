using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Palette;
using Content.Shared.Construction;
using Content.Shared.Construction.Prototypes;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Client.UserInterface.Themes;
using Robust.Shared.RichText;
using Robust.Shared.Utility;

namespace Content.Client.Construction.UI.Controls;

public sealed class ConstructionGuideView : Control
{
    // I no find way this colors from current theme
    private static readonly Color MaterialsCountColor = Palettes.Gold.Text;
    private static readonly Color ConditionLabelColor = Palettes.Slate.TextDark;

    public ConstructionGuide? CurrentGuide { get; private set; }

    private BoxContainer _rootBox;

    /// <summary>
    /// Used in <see cref="AddStep"/> where incremented and needs
    /// for create <see cref="RecipeRecordRow"/>.
    /// </summary>
    /// <remarks>
    /// Set to <code>0</code> in <see cref="ClearSteps"/>.
    /// </remarks>
    private int _currentStep = 0;

    public ConstructionGuideView()
    {
        _rootBox = new VBox() { SeparationOverride = 4 };
        AddChild(_rootBox);
    }

    public void SetGuide(ConstructionGuide guide)
    {
        if (guide == CurrentGuide)
            return;

        CurrentGuide = guide;
        ClearSteps();

        foreach (var entry in guide.Entries)
        {

        }
    }

    private void ClearSteps()
    {
        _rootBox.RemoveAllChildren();
        _currentStep = 0;
    }

    private void AddStep(
        ConstructionGuideStepInfo stepInfo,
        IEnumerable<ConstructionGuideConditionInfo> conditions
    )
    {
        _currentStep++;
        AddChild(new RecipeRecordRow(_currentStep, new([], FormattedString.Empty, [])));
    }

    private readonly record struct RecipeStepInfo(
        IEnumerable<Texture> Icons,
        FormattedString Descriprion,
        IEnumerable<FormattedString> Conditions
    );

    private sealed class RecipeRecordRow : BoxContainer
    {
        public Vector2 IconSize { get; set; } = new(24);

        public RecipeRecordRow(int number, RecipeStepInfo stepInfo)
        {
            var iconsBox = new VBox() { SeparationOverride = 1 };
            foreach (var icon in stepInfo.Icons)
                iconsBox.AddChild(new TextureRect()
                {
                    Texture = icon,
                    SetSize = IconSize,
                    Stretch = TextureRect.StretchMode.KeepAspectCentered
                });

            AddChild(iconsBox);
            AddChild(new Label() { Text = $"{number}." });

            var textBox = new VBox();
            var descLabel = new RichTextLabel()
            {
                HorizontalExpand = true
            };

            descLabel.SetMessage((FormattedMessage)stepInfo.Descriprion);
            textBox.AddChild(descLabel);

            var conditionsBox = new VBox();
            var bulletLabel = new RichTextLabel();
            bulletLabel.SetMessage(
                FormattedMessage.FromMarkupOrThrow("[bullet]"),
                ConditionLabelColor
            );

            foreach (var cond in stepInfo.Conditions)
            {
                var box = new HBox();
                var label = new RichTextLabel();
                label.SetMessage((FormattedMessage)cond, ConditionLabelColor);

                box.AddChild(bulletLabel);
                box.AddChild(label);

                AddChild(box);
            }
        }
    }
}
