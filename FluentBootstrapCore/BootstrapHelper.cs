using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Collections.Generic;

namespace FluentBootstrapCore
{
    public class BootstrapHelper<TModel>(IHtmlHelper<TModel> helper) : IBootstrapHelper
    {
        public IHtmlHelper HtmlHelper => helper;

        #region Content
        #region Typography
        public BootstrapContent<Heading> Heading(byte size = 1, object? content = null)
        {
            if (size < 1) size = 1;
            else if (size > 6) size = 6;

            var heading = new Heading(size);
            heading.AppendContent(content);
            return new BootstrapContent<Heading>(HtmlHelper, heading);
        }

        public BootstrapContent<Heading> Heading1(object? content = null) => Heading(1, content);

        public BootstrapContent<Heading> Heading2(object? content = null) => Heading(2, content);

        public BootstrapContent<Heading> Heading3(object? content = null) => Heading(3, content);

        public BootstrapContent<Heading> Heading4(object? content = null) => Heading(4, content);

        public BootstrapContent<Heading> Heading5(object? content = null) => Heading(5, content);

        public BootstrapContent<Heading> Heading6(object? content = null) => Heading(6, content);

        public BootstrapContent<HtmlElement> Lead(object? content = null)
        {
            var lead = new HtmlElement("p", Css.Lead)
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(HtmlHelper, lead);
        }

        public BootstrapContent<HtmlElement> Mark(object? content = null)
        {
            var mark = new HtmlElement("mark")
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(HtmlHelper, mark);
        }

        public BootstrapContent<HtmlElement> Abbr(object? content = null, bool initialism = false)
        {
            var abbr = new HtmlElement("abbr")
            {
                Content = content
            };
            if (initialism)
                abbr.AddCss(Css.Initialism);
            return new BootstrapContent<HtmlElement>(HtmlHelper, abbr);
        }

        public BootstrapContent<Blockquote> Blockquote(object? content = null, object? footerContent = null)
        {
            var blockquote = new Blockquote
            {
                Content = content,
                Footer = footerContent
            };
            return new BootstrapContent<Blockquote>(HtmlHelper, blockquote);
        }

        public BootstrapContent<List> List(ListType listType = ListType.Unstyled)
        {
            var list = new List(listType);
            return new BootstrapContent<List>(HtmlHelper, list);
        }

        /// <summary>
        /// Description list laid out with the grid (<c>dl.row</c>); its <c>dt</c>/<c>dd</c> children get column classes.
        /// </summary>
        public BootstrapContent<DescriptionList> DescriptionList()
        {
            var descriptionList = new DescriptionList();
            return new BootstrapContent<DescriptionList>(HtmlHelper, descriptionList);
        }

        /// <summary>
        /// Attribution of a blockquote (<c>figcaption.blockquote-footer</c>) for use inside a <c>figure</c> next to the blockquote.
        /// </summary>
        public BootstrapContent<HtmlElement> BlockquoteFooter(object? content = null)
        {
            var footer = new HtmlElement("figcaption", Css.BlockquoteFooter)
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(HtmlHelper, footer);
        }
        #endregion

        public BootstrapContent<Image> Image(string src, string? alt = null)
        {
            var image = new Image();
            image.MergeAttribute("src", src);
            image.MergeAttribute("alt", alt);
            return new BootstrapContent<Image>(helper, image);
        }
        #endregion

        #region Layout
        public BootstrapContent<Container> Container()
        {
            return new BootstrapContent<Container>(HtmlHelper, new Container());
        }

        public BootstrapContent<GridRow> Row()
        {
            return new BootstrapContent<GridRow>(HtmlHelper, new GridRow());
        }

        public BootstrapContent<GridColumn> Column()
        {
            return new BootstrapContent<GridColumn>(HtmlHelper, new GridColumn());
        }
        #endregion

        #region DOM
        public BootstrapContent<HtmlElement> Element(string tagName, object? content = null)
        {
            var element = new HtmlElement(tagName)
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(helper, element);
        }

        public BootstrapContent<HtmlElement> Paragraph(object? content = null)
        {
            var p = new HtmlElement("p") { Content = content };
            return new BootstrapContent<HtmlElement>(helper, p);
        }

        public BootstrapContent<HtmlElement> Div()
        {
            var div = new HtmlElement("div");
            return new BootstrapContent<HtmlElement>(HtmlHelper, div);
        }

        public BootstrapContent<HtmlElement> IFrame(string src, string? width = null, string? height = null, byte frameborder = 0, string? title = null, bool allowFullscreen = false)
        {
            var iframe = new HtmlElement("iframe");
            iframe.MergeAttribute("src", src);
            if (width != null)
                iframe.MergeAttribute("width", width);
            if (height != null)
                iframe.MergeAttribute("height", height);
            if (frameborder > 0)
                iframe.MergeAttribute("frameborder", frameborder);
            if (title != null)
                iframe.MergeAttribute("title", title);
            if (allowFullscreen)
                iframe.MergeAttribute("allowfullscreen");
            return new BootstrapContent<HtmlElement>(HtmlHelper, iframe);
        }

        public BootstrapContent<HtmlElement> Span(object? content = null)
        {
            var span = new HtmlElement("span")
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(HtmlHelper, span);
        }
        #endregion

        #region Components
        public BootstrapContent<Accordion> Accordion()
        {
            var accordion = new Accordion();
            return new BootstrapContent<Accordion>(HtmlHelper, accordion);
        }

        public BootstrapContent<Alert> Alert(
            object? content = null,
            string? heading = null)
        {
            var component = new Alert
            {
                Heading = heading,
                Content = content
            };
            return new BootstrapContent<Alert>(HtmlHelper, component);
        }

        public BootstrapContent<Badge> Badge(object? content = null)
        {
            var badge = new Badge() { Content = content };
            return new BootstrapContent<Badge>(HtmlHelper, badge);
        }

        public BootstrapContent<Breadcrumb> Breadcrumb(string? divider = null)
        {
            var breadcrumb = new Breadcrumb();
            if (divider != null)
                breadcrumb.MergeStyle("--bs-breadcrumb-divider", $"'{divider}'");
            return new BootstrapContent<Breadcrumb>(HtmlHelper, breadcrumb);
        }

        public BootstrapContent<Button> Button(object? content = null)
        {
            var button = new Button() { Content = content };
            return new BootstrapContent<Button>(helper, button);
        }

        public BootstrapContent<ButtonGroup> ButtonGroup()
        {
            var buttonGroup = new ButtonGroup();
            return new BootstrapContent<ButtonGroup>(helper, buttonGroup);
        }

        public BootstrapContent<ButtonToolbar> ButtonToolbar()
        {
            var buttonToolbar = new ButtonToolbar();
            return new BootstrapContent<ButtonToolbar>(helper, buttonToolbar);
        }

        /// <summary>
        /// Card is new version of old Panel
        /// </summary>
        /// <returns></returns>
        public BootstrapContent<Card> Card(
            string? header = null,
            string? footer = null)
        {
            var card = new Card();
            if (header != null)
                card.Header = header;
            if (footer != null)
                card.Footer = footer;
            return new BootstrapContent<Card>(HtmlHelper, card);
        }

        public BootstrapContent<CardGroup> CardGroup()
        {
            var cardGroup = new CardGroup();
            return new BootstrapContent<CardGroup>(HtmlHelper, cardGroup);
        }

        public BootstrapContent<Carousel> Carousel()
        {
            var carousel = new Carousel();
            return new BootstrapContent<Carousel>(HtmlHelper, carousel);
        }

        public BootstrapContent<CheckBox> CheckBox()
        {
            var checkbox = new CheckBox();
            return new BootstrapContent<CheckBox>(HtmlHelper, checkbox);
        }

        public CompositeContent<CheckButton> CheckButton(string? label = null)
        {
            var checkButton = new CheckButton
            {
                Content = label
            };
            return new CompositeContent<CheckButton>(HtmlHelper, checkButton);
        }

        public BootstrapContent<CloseButton> CloseButton()
        {
            var closeButton = new CloseButton();
            return new BootstrapContent<CloseButton>(HtmlHelper, closeButton);
        }

        public BootstrapContent<Collapse> Collapse()
        {
            var collapse = new Collapse();
            return new BootstrapContent<Collapse>(HtmlHelper, collapse);
        }

        public BootstrapContent<Offcanvas> Offcanvas(OffcanvasPlacement placement = OffcanvasPlacement.Start, Breakpoint? responsive = null)
        {
            var offcanvas = new Offcanvas(placement, responsive);
            return new BootstrapContent<Offcanvas>(HtmlHelper, offcanvas);
        }

        public BootstrapContent<Dropdown> Dropdown()
        {
            var dropdown = new Dropdown();
            return new BootstrapContent<Dropdown>(HtmlHelper, dropdown);
        }

        /// <summary>
        /// Standalone dropdown menu (e.g. to render a menu without a toggle).
        /// </summary>
        public BootstrapContent<DropdownMenu> DropdownMenu()
        {
            var dropdownMenu = new DropdownMenu();
            return new BootstrapContent<DropdownMenu>(HtmlHelper, dropdownMenu);
        }

        public BootstrapContent<Figure> Figure()
        {
            var figure = new Figure();
            return new BootstrapContent<Figure>(HtmlHelper, figure);
        }

        /// <summary>
        /// Figure with a fluid, rounded image and an optional caption.
        /// </summary>
        public BootstrapContent<Figure> Figure(string src, string? alt = null, object? caption = null)
        {
            var figure = new Figure();
            var image = new Image
            {
                Source = src,
                Alt = alt,
                Fluid = true
            };
            image.AddCss(Css.FigureImg);
            image.GetOptions<Options.BorderOptions>().BorderRadius = BorderRadius.Rounded;
            figure.AddChild(image);
            if (caption != null)
                figure.AddChild(new FigureCaption { Content = caption });
            return new BootstrapContent<Figure>(HtmlHelper, figure);
        }

        public BootstrapContent<Input> Hidden(string? name = null, object? value = null)
        {
            var input = new Input
            {
                Type = FormInputType.Hidden,
                Name = name,
                Value = value
            };

            return new BootstrapContent<Input>(helper, input);
        }

        public BootstrapContent<Icon> Icon(IconType iconType, object? content = null)
        {
            var icon = new Icon(iconType)
            {
                Content = content
            };
            return new BootstrapContent<Icon>(HtmlHelper, icon);
        }

        public BootstrapContent<Input> Input()
        {
            var input = new Input();
            return new BootstrapContent<Input>(HtmlHelper, input);
        }

        public BootstrapContent<InputButton> InputButton()
        {
            var inputButton = new InputButton();
            return new BootstrapContent<InputButton>(HtmlHelper, inputButton);
        }

        public BootstrapContent<InputGroup> InputGroup()
        {
            var inputGroup = new InputGroup();
            return new BootstrapContent<InputGroup>(HtmlHelper, inputGroup);
        }

        public BootstrapContent<Label> Label(object? content = null, string? @for = null)
        {
            var label = new Label(content)
            {
                For = @for
            };
            label.AddCss(Css.FormLabel);
            return new BootstrapContent<Label>(HtmlHelper, label);
        }

        public BootstrapContent<LinkButton> LinkButton(object? content, string href = "#")
        {
            var linkButton = new LinkButton
            {
                Content = content,
                Href = href
            };
            return new BootstrapContent<LinkButton>(HtmlHelper, linkButton);
        }

        public BootstrapContent<LinkButton> LinkButton(string text, string action, string controller, object? routeValues = null)
        {
            var linkButton = new LinkButton(text);
            var urlHelperFactory = HtmlHelper.ViewContext.HttpContext.RequestServices.GetService(typeof(IUrlHelperFactory)) as IUrlHelperFactory;
            var urlHelper = urlHelperFactory?.GetUrlHelper(HtmlHelper.ViewContext);
            var urlActionContext = new UrlActionContext() { Action = action, Controller = controller, Values = routeValues };
            var url = urlHelper?.Action(urlActionContext);
            linkButton.MergeAttribute("href", url);
            return new BootstrapContent<LinkButton>(HtmlHelper, linkButton);
        }

        public BootstrapContent<Link> Link(object? content = null, string href = "#")
        {
            var link = new Link()
            {
                Href = href,
                Content = content
            };
            return new BootstrapContent<Link>(HtmlHelper, link);
        }

        public BootstrapContent<Link> Link(string text, string action, string controller, object? routeValues = null)
        {
            var link = new Link() { Content = text };
            var urlHelper = HtmlHelper.GetUrlHelper();
            var urlActionContext = new UrlActionContext() { Action = action, Controller = controller, Values = routeValues };
            var url = urlHelper?.Action(urlActionContext);
            link.MergeAttribute("href", url);
            return new BootstrapContent<Link>(HtmlHelper, link);
        }

        public BootstrapContent<ListGroup> ListGroup(ListGroupType type = ListGroupType.Unordered)
        {
            var listGroup = new ListGroup(type);
            return new BootstrapContent<ListGroup>(HtmlHelper, listGroup);
        }

        public BootstrapContent<Modal> Modal(
            string? title = null,
            object? content = null)
        {
            var modal = new Modal
            {
                Header = title,
                Content = content
            };
            return new BootstrapContent<Modal>(HtmlHelper, modal);
        }

        public BootstrapContent<NavList> NavList()
        {
            var nav = new NavList();
            return new BootstrapContent<NavList>(HtmlHelper, nav);
        }

        public BootstrapContent<Nav> Nav()
        {
            var nav = new Nav();
            return new BootstrapContent<Nav>(HtmlHelper, nav);
        }
        public BootstrapContent<Navbar> Navbar()
        {
            var navbar = new Navbar();
            return new BootstrapContent<Navbar>(helper, navbar);
        }

        public BootstrapContent<Pagination> Pagination()
        {
            var component = new Pagination();
            return new BootstrapContent<Pagination>(HtmlHelper, component);
        }

        /// <summary>
        /// Creates a placeholder (<c>span.placeholder</c>). Pass a condition (e.g. <c>Model.IsBusy</c>); when false the span is still rendered but without the <c>placeholder</c> class.
        /// </summary>
        public BootstrapContent<Placeholder> Placeholder(bool value = true)
        {
            var placeholder = new Placeholder();
            if (!value)
                placeholder.RemoveCss(Css.Placeholder);
            return new BootstrapContent<Placeholder>(HtmlHelper, placeholder);
        }

        public BootstrapContent<Progress> Progress()
        {
            var progress = new Progress();
            return new BootstrapContent<Progress>(HtmlHelper, progress);
        }

        /// <summary>
        /// Standalone progress bar that wraps itself in a <c>div.progress</c>. Use <see cref="Progress"/> to hold several bars.
        /// </summary>
        public BootstrapContent<ProgressBar> ProgressBar()
        {
            var progressBar = new ProgressBar();
            return new BootstrapContent<ProgressBar>(HtmlHelper, progressBar);
        }

        public CompositeContent<Popover> PopoverButton(string? title, string popoverContent)
        {
            var component = new Popover
            {
                PopoverTitle = title,
                PopoverContent = popoverContent
            };
            return new CompositeContent<Popover>(HtmlHelper, component);
        }

        public CompositeContent<Popover> PopoverLink(string? title, string popoverContent)
        {
            var component = new Popover(true)
            {
                PopoverTitle = title,
                PopoverContent = popoverContent
            };
            return new CompositeContent<Popover>(HtmlHelper, component);
        }

        public BootstrapContent<RadioButton> Radio()
        {
            var component = new RadioButton();
            return new BootstrapContent<RadioButton>(HtmlHelper, component);
        }

        public CompositeContent<CheckButton> RadioButton(string? content = null)
        {
            var button = new CheckButton
            {
                Content = content,
                Radio = true
            };
            return new CompositeContent<CheckButton>(HtmlHelper, button);
        }

        public BootstrapContent<Range> Range(int min = 0, int max = 0, double step = 0)
        {
            var component = new Range()
            {
                Min = min,
                Max = max,
                Step = step
            };
            return new BootstrapContent<Range>(HtmlHelper, component);
        }

        public BootstrapContent<Select> Select(string name, IEnumerable<SelectListItem> selectList)
        {
            var select = new Select
            {
                Name = name,
                SelectList = selectList
            };
            return new BootstrapContent<Select>(helper, select);
        }

        /// <summary>
        /// Loading spinner (<c>div.spinner-border</c> or <c>div.spinner-grow</c>; pass <paramref name="inline"/> = <c>true</c> for a <c>span</c> inside buttons).
        /// </summary>
        public BootstrapContent<Spinner> Spinner(SpinnerType type = SpinnerType.Border, bool inline = false)
        {
            var spinner = new Spinner(inline) { Type = type };
            return new BootstrapContent<Spinner>(HtmlHelper, spinner);
        }

        public BootstrapContent<Toast> Toast()
        {
            var toast = new Toast();
            return new BootstrapContent<Toast>(HtmlHelper, toast);
        }

        public BootstrapContent<ToastContainer> ToastContainer()
        {
            var toastContainer = new ToastContainer();
            return new BootstrapContent<ToastContainer>(HtmlHelper, toastContainer);
        }

        public BootstrapContent<Table> Table()
        {
            var table = new Table();
            return new BootstrapContent<Table>(HtmlHelper, table);
        }
        #endregion

        #region Forms
        public BootstrapContent<Form> Form()
        {
            var form = new Form();
            return new BootstrapContent<Form>(helper, form);
        }

        public BootstrapContent<Form, TModel> Form(string action, string controller, FormMethod method = FormMethod.Post, object? routeValues = null)
        {
            var htmlHelper = HtmlHelper;
            var urlHelperFactory = htmlHelper.ViewContext.HttpContext.RequestServices.GetService(typeof(IUrlHelperFactory)) as IUrlHelperFactory;
            var urlHelper = urlHelperFactory?.GetUrlHelper(htmlHelper.ViewContext);
            var urlActionContext = new UrlActionContext() { Action = action, Controller = controller, Values = routeValues };
            var url = urlHelper?.Action(urlActionContext);
            var form = new Form
            {
                Action = url,
                Method = method.ToString()
            };
            return new BootstrapContent<Form, TModel>(helper, form);
        }

        public BootstrapContent<FormCheck> FormCheck(string? label = null)
        {
            var formCheck = new FormCheck
            {
                Label = label
            };
            return new BootstrapContent<FormCheck>(helper, formCheck);
        }

        public BootstrapContent<FormInput> FormInput(string? label = null)
        {
            var formInput = new FormInput
            {
                Label = label
            };
            return new BootstrapContent<FormInput>(helper, formInput);
        }

        public BootstrapContent<FormRadio> FormRadio(string? label = null)
        {
            var radio = new FormRadio(label);
            return new BootstrapContent<FormRadio>(helper, radio);
        }

        public BootstrapContent<FormRange> FormRange(string? label = null, int min = 0, int max = 0, double step = 0)
        {
            var range = new FormRange()
            {
                Label = label,
                Min = min,
                Max = max,
                Step = step
            };
            return new BootstrapContent<FormRange>(helper, range);
        }

        public BootstrapContent<FormSelect> FormSelect(string? label = null)
        {
            var select = new FormSelect()
            {
                Label = label
            };
            return new BootstrapContent<FormSelect>(helper, select);
        }

        public BootstrapContent<FormTextArea> FormTextArea(string? label = null)
        {
            var formTextArea = new FormTextArea
            {
                Label = label
            };
            return new BootstrapContent<FormTextArea>(helper, formTextArea);
        }

        /// <summary>
        /// Standalone <c>valid-feedback</c> (or <c>valid-tooltip</c>) element, for controls without feedback support,
        /// e.g. an input inside an input group. It must be rendered right after the input it belongs to.
        /// </summary>
        public BootstrapContent<HtmlElement> ValidFeedback(object? content = null, bool tooltip = false)
        {
            var feedback = new HtmlElement("div", tooltip ? Css.ValidTooltip : Css.ValidFeedback)
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(HtmlHelper, feedback);
        }

        /// <summary>
        /// Standalone <c>invalid-feedback</c> (or <c>invalid-tooltip</c>) element, for controls without feedback support,
        /// e.g. an input inside an input group. It must be rendered right after the input it belongs to.
        /// </summary>
        public BootstrapContent<HtmlElement> InvalidFeedback(object? content = null, bool tooltip = false)
        {
            var feedback = new HtmlElement("div", tooltip ? Css.InvalidTooltip : Css.InvalidFeedback)
            {
                Content = content
            };
            return new BootstrapContent<HtmlElement>(HtmlHelper, feedback);
        }
        #endregion
    }
}
