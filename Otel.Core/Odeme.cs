namespace Otel.Core;

// Gerçek ödeme yok; yalnızca benzetim.
public interface IOdemeYontemi
{
    bool Ode(decimal tutar);
}

public class NakitOdeme : IOdemeYontemi
{
    public bool Ode(decimal tutar) => tutar > 0;
}

public class SahteKartOdeme : IOdemeYontemi
{
    private readonly decimal _limit;
    public SahteKartOdeme(decimal limit) => _limit = limit;
    public bool Ode(decimal tutar) => tutar > 0 && tutar <= _limit;
}
