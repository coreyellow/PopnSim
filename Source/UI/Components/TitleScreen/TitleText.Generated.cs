//Code for TitleScreen/TitleText (Container)
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components.TitleScreen;
[global::Gum.DataTypes.GumElement("TitleScreen/TitleText")]
partial class TitleText : global::Gum.Forms.Controls.FrameworkElement
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("TitleScreen/TitleText");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new TitleText(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(TitleText)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("TitleScreen/TitleText", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public TextRuntime TitleText1 { get; protected set; }
    public TextRuntime TitleText2 { get; protected set; }
    public TextRuntime TitleText3 { get; protected set; }
    public TextRuntime TitleText4 { get; protected set; }
    public TextRuntime TitleText5 { get; protected set; }
    public TextRuntime TitleText6 { get; protected set; }
    public TextRuntime TitleText7 { get; protected set; }
    public TextRuntime TitleText8 { get; protected set; }

    public TitleText(InteractiveGue visual) : base(visual)
    {
    }
    public TitleText()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        TitleText1 = this.Visual?.GetGraphicalUiElementByName("TitleText1") as global::Gum.GueDeriving.TextRuntime;
        TitleText2 = this.Visual?.GetGraphicalUiElementByName("TitleText2") as global::Gum.GueDeriving.TextRuntime;
        TitleText3 = this.Visual?.GetGraphicalUiElementByName("TitleText3") as global::Gum.GueDeriving.TextRuntime;
        TitleText4 = this.Visual?.GetGraphicalUiElementByName("TitleText4") as global::Gum.GueDeriving.TextRuntime;
        TitleText5 = this.Visual?.GetGraphicalUiElementByName("TitleText5") as global::Gum.GueDeriving.TextRuntime;
        TitleText6 = this.Visual?.GetGraphicalUiElementByName("TitleText6") as global::Gum.GueDeriving.TextRuntime;
        TitleText7 = this.Visual?.GetGraphicalUiElementByName("TitleText7") as global::Gum.GueDeriving.TextRuntime;
        TitleText8 = this.Visual?.GetGraphicalUiElementByName("TitleText8") as global::Gum.GueDeriving.TextRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
