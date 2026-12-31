//Code for Custom/ProgressBar (Container)
using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using RenderingLibrary.Graphics;
using System.Linq;
namespace Content.Components.Custom;
partial class ProgressBar : global::Gum.Forms.Controls.FrameworkElement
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
            var visual = new global::MonoGameGum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetElementSave("Custom/ProgressBar") ?? throw new System.InvalidOperationException("Could not find an element named Custom/ProgressBar - did you forget to load a Gum project?");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new ProgressBar(visual);
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(ProgressBar)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("Custom/ProgressBar", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public ContainerRuntime Bar { get; protected set; }
    public RectangleRuntime Border { get; protected set; }
    public RectangleRuntime RectangleInstance { get; protected set; }

    public float Percentage
    {
        get => RectangleInstance.Width;
        set => RectangleInstance.Width = value;
    }

    public ProgressBar(InteractiveGue visual) : base(visual)
    {
    }
    public ProgressBar()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        Bar = this.Visual?.GetGraphicalUiElementByName("Bar") as global::MonoGameGum.GueDeriving.ContainerRuntime;
        Border = this.Visual?.GetGraphicalUiElementByName("Border") as global::MonoGameGum.GueDeriving.RectangleRuntime;
        RectangleInstance = this.Visual?.GetGraphicalUiElementByName("RectangleInstance") as global::MonoGameGum.GueDeriving.RectangleRuntime;
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
