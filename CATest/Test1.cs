namespace CATest;
using Microsoft.Playwright.MSTest;
using Microsoft.Playwright;

[TestClass]
public class Tests : PageTest
{
    [TestMethod]
    public async Task MyTest()
    {
        await Page.GotoAsync("https://localhost:7068/");
        await Page.GetByRole(AriaRole.Heading, new() { Name = "Dog Images" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading)).ToContainTextAsync("Dog Images");
        await Page.GetByText("How many pictures?").ClickAsync();
        await Page.GetByRole(AriaRole.Spinbutton, new() { Name = "How many pictures?" }).ClickAsync();
        await Expect(Page.Locator("label")).ToContainTextAsync("How many pictures?");
        await Expect(Page.GetByRole(AriaRole.Spinbutton, new() { Name = "How many pictures?" })).ToHaveValueAsync("3");
        await Expect(Page.GetByRole(AriaRole.Article)).ToMatchAriaSnapshotAsync("- article:\n  - heading \"Dog Images\" [level=1]\n  - text: How many pictures?\n  - spinbutton \"How many pictures?\": \"3\"\n  - button \"Submit\"\n  - paragraph: Showing 3 picture(s)\n  - img \"A dog\"\n  - img \"A dog\"\n  - img \"A dog\"");
        await Page.GetByRole(AriaRole.Spinbutton, new() { Name = "How many pictures?" }).ClickAsync();
        await Page.GetByRole(AriaRole.Spinbutton, new() { Name = "How many pictures?" }).FillAsync("5");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
        await Page.GetByText("Showing 5 picture(s)").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Navigation)).ToContainTextAsync("Breed Search");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Breed Search" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading)).ToContainTextAsync("Breed Search");
        await Expect(Page.GetByLabel("Breed")).ToMatchAriaSnapshotAsync("- combobox \"Breed\":\n  - option \"-- Select a breed --\" [selected]\n  - option \"affenpinscher\"\n  - option \"african\"\n  - option \"airedale\"\n  - option \"akita\"\n  - option \"appenzeller\"\n  - option \"australian\"\n  - option \"bakharwal\"\n  - option \"basenji\"\n  - option \"beagle\"\n  - option \"bluetick\"\n  - option \"bolognese\"\n  - option \"borzoi\"\n  - option \"bouvier\"\n  - option \"boxer\"\n  - option \"brabancon\"\n  - option \"briard\"\n  - option \"buhund\"\n  - option \"bulldog\"\n  - option \"bullterrier\"\n  - option \"cattledog\"\n  - option \"cavapoo\"\n  - option \"chihuahua\"\n  - option \"chinook\"\n  - option \"chippiparai\"\n  - option \"chow\"\n  - option \"clumber\"\n  - option \"cockapoo\"\n  - option \"collie\"\n  - option \"coonhound\"\n  - option \"corgi\"\n  - option \"cotondetulear\"\n  - option \"dachshund\"\n  - option \"dalmatian\"\n  - option \"dane\"\n  - option \"danishswedish\"\n  - option \"deerhound\"\n  - option \"dhole\"\n  - option \"dingo\"\n  - option \"doberman\"\n  - option \"elkhound\"\n  - option \"entlebucher\"\n  - option \"eskimo\"\n  - option \"finnish\"\n  - option \"frise\"\n  - option \"gaddi\"\n  - option \"german\"\n  - option \"greyhound\"\n  - option \"groenendael\"\n  - option \"havanese\"\n  - option \"hound\"\n  - option \"husky\"\n  - option \"keeshond\"\n  - option \"kelpie\"\n  - option \"kombai\"\n  - option \"komondor\"\n  - option \"kuvasz\"\n  - option \"labradoodle\"\n  - option \"labrador\"\n  - option \"leonberg\"\n  - option \"lhasa\"\n  - option \"lundehund\"\n  - option \"malamute\"\n  - option \"malinois\"\n  - option \"maltese\"\n  - option \"mastiff\"\n  - option \"mexicanhairless\"\n  - option \"mix\"\n  - option \"mountain\"\n  - option \"mudhol\"\n  - option \"newfoundland\"\n  - option \"otterhound\"\n  - option \"ovcharka\"\n  - option \"papillon\"\n  - option \"pariah\"\n  - option \"pekinese\"\n  - option \"pembroke\"\n  - option \"pinscher\"\n  - option \"pitbull\"\n  - option \"pointer\"\n  - option \"pomeranian\"\n  - option \"poodle\"\n  - option \"pug\"\n  - option \"puggle\"\n  - option \"pyrenees\"\n  - option \"rajapalayam\"\n  - option \"redbone\"\n  - option \"retriever\"\n  - option \"ridgeback\"\n  - option \"rottweiler\"\n  - option \"rough\"\n  - option \"saluki\"\n  - option \"samoyed\"\n  - option \"schipperke\"\n  - option \"schnauzer\"\n  - option \"segugio\"\n  - option \"setter\"\n  - option \"sharpei\"\n  - option \"sheepdog\"\n  - option \"shiba\"\n  - option \"shihtzu\"\n  - option \"spaniel\"\n  - option \"spitz\"\n  - option \"springer\"\n  - option \"stbernard\"\n  - option \"terrier\"\n  - option \"tervuren\"\n  - option \"vizsla\"\n  - option \"waterdog\"\n  - option \"weimaraner\"\n  - option \"whippet\"\n  - option \"wolfhound\"");
        await Page.GetByLabel("Breed").SelectOptionAsync(new[] { "airedale" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();
        await Page.GetByLabel("Breed").SelectOptionAsync(new[] { "corgi" });
        await Page.GetByLabel("Sub-breed").SelectOptionAsync(new[] { "cardigan" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();
    }
}