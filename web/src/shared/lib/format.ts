const formatters = new Map<string, Intl.NumberFormat>();

export function formatMoney(amount: number, currency = 'MXN'): string {
  let fmt = formatters.get(currency);
  if (!fmt) {
    fmt = new Intl.NumberFormat('es-MX', { style: 'currency', currency, maximumFractionDigits: 2 });
    formatters.set(currency, fmt);
  }
  return fmt.format(amount);
}
