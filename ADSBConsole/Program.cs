using ADSBDecoder;

if (!Radio.DeviceExists)
{
    Console.WriteLine("No RTL-SDR device found. Check it is plugged in (lsusb | grep 0bda).");
    return 1;
}

// Must be a multiple of 512 (the USB transfer size) or rtlsdr_read_sync fails.
// 262144 bytes = 131072 IQ pairs, ~65 ms of air time per chunk.
Radio radio = new Radio(0, 262_144);
AircraftRegistry registry = new AircraftRegistry();

bool running = true;
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    running = false;
};

Console.Clear();
Console.CursorVisible = false;

DateTime nextDraw = DateTime.UtcNow;
long messageCount = 0;

while (running)
{
    if (!radio.ReadChunk() || radio.Chunk is null)
    {
        Console.WriteLine("Failed to read chunk");
        break;
    }

    ushort[] magnitudes = ChunkConverter.Magnitudes(radio.Chunk);

    foreach (AdsbMessage message in FrameDecoder.ScanChunk(magnitudes))
    {
        registry.ConsumeMessage(message);
        messageCount++;
    }

    if (DateTime.UtcNow >= nextDraw)
    {
        Console.SetCursorPosition(0, 0);
        Console.Write(registry);
        Console.WriteLine($"{messageCount} messages decoded. Ctrl+C to quit.");
        nextDraw = DateTime.UtcNow.AddSeconds(1);
    }
}

Console.CursorVisible = true;
return 0;
