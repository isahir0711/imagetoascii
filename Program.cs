using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

HashSet<string> supportedTypes = [".jpeg", ".png", ".jpg"];

if (args.Length > 1)
{
    Console.WriteLine("Too many arguments");
    return;
}

if (args.Length == 0)
{
    Console.WriteLine("Specify an image path");
    return;
}

bool res = File.Exists(args[0]);

if (!res)
{
    Console.WriteLine("The specified file doesn't exists");
    return;
}

var fileDetails = new FileInfo(args[0]);
var type = fileDetails.Extension;

if (!supportedTypes.Contains(type))
{
    Console.WriteLine("Unsupported file type");
    return;
}

string imagePath = args[0];

using Image<Rgba32> image = Image.Load<Rgba32>(imagePath);

int targetHeight = 50;
int targetWidth = (int)(image.Width * targetHeight / image.Height * 2.0);
image.Mutate(x => x.Resize(targetWidth, targetHeight));

image.Mutate(x => x.Grayscale());

Rgba32[] pixelArray = new Rgba32[image.Width * image.Height];
image.CopyPixelDataTo(pixelArray);

for (int y = 0; y < image.Height; y++)
{
    for (int x = 0; x < image.Width; x++)
    {
        int index = y * image.Width + x;
        Rgba32 pixel = pixelArray[index];

        byte brightness = pixel.R;
        char asciiChar = brightness switch
        {
            <= 50 => '@',
            <= 60 => '#',
            <= 70 => 'N',
            <= 80 => 'M',
            <= 90 => 'W',
            <= 100 => '%',
            <= 110 => '8',
            <= 120 => '&',
            <= 130 => 'o',
            <= 140 => 'a',
            <= 150 => ':',
            <= 160 => '*',
            <= 170 => '.',
            <= 180 => '-',
            <= 200 => ',',
            <= 225 => '`',
            _ => ' '
        };

        Console.Write(asciiChar);

    }
    Console.WriteLine();
}
