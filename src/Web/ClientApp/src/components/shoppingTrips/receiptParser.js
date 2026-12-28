const NOISE_PATTERN = /^(total|subtotal|descuento|desc\b|base|iva\b[^a-z]|excluidos|ajuste|cambio|cash|card|efectivo|tarjeta|forma|pago|gratuity|tip|vuelto|propina|ticket|recibo|cliente|estimado|caja|tienda|fecha|aprob|cufe|nit|res\.?|sistema|ncr|discrim|impuestos|linea|somos|vig\b|amount|balance|change|direccion|documento|doc\b|dian)/i;
const NUMBER_TOKEN = /\d{1,3}(?:[.,]\d{3})+(?:[.,]\d{2})?|\d+[.,]\d{2}|\d+/g;
const UNIT_PREFIX = /^\s*\d{1,3}(?:[.,]\d{3})*(?:[.,]\d+)?\s*(unds?|kg|gr|g|l|ml|un|uni)\b/i;
const LEADING_INDEX_BARCODE = /^\s*\d{1,3}\s+\d{10,14}\s*/;

function parseNumberToken(token) {
  const lastSep = Math.max(token.lastIndexOf('.'), token.lastIndexOf(','));
  const decimals = token.length - lastSep - 1;

  if (decimals === 2) {
    const intPart = token.slice(0, lastSep).replace(/[.,]/g, '');
    return parseFloat(`${intPart || '0'}.${token.slice(lastSep + 1)}`);
  }

  return parseFloat(token.replace(/[.,]/g, ''));
}

function isPriceToken(token) {
  const lastSep = Math.max(token.lastIndexOf('.'), token.lastIndexOf(','));
  if (lastSep < 0) return false;
  return token.length - lastSep - 1 === 2;
}

function cleanName(text) {
  return text
    .replace(LEADING_INDEX_BARCODE, ' ')
    .replace(NUMBER_TOKEN, ' ')
    .replace(/\d{8,}/g, ' ')
    .replace(/[|·•:]+/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
}

function looksLikeName(text) {
  const letters = (text.match(/[a-zA-Z]/g) || []).length;
  if (letters < 4) return false;
  const upper = (text.match(/[A-ZÁÉÍÓÚÑ]/g) || []).length;
  if (upper / letters < 0.6) return false;
  const words = text.split(/\s+/).filter(Boolean);
  return words.length >= 2;
}

export function parseReceiptText(text) {
  const lines = text.split(/\r?\n/).map((l) => l.trim()).filter(Boolean);
  const items = [];
  let lastName = '';

  for (const line of lines) {
    if (NOISE_PATTERN.test(line)) continue;

    const tokens = line.match(NUMBER_TOKEN) || [];
    const priceTokens = tokens.filter(isPriceToken);
    const unitPrefixMatch = line.match(UNIT_PREFIX);

    if (priceTokens.length > 0) {
      const price = parseNumberToken(priceTokens[priceTokens.length - 1]);
      let quantity = 1;

      if (unitPrefixMatch) {
        const qtyToken = unitPrefixMatch[0].trim().split(/\s+/)[0];
        if (/^\d+$/.test(qtyToken)) {
          const qty = parseInt(qtyToken, 10);
          if (qty >= 1) quantity = qty;
        }
      }

      const name = cleanName(line);

      if (looksLikeName(name)) {
        items.push({ name, quantity, price });
        lastName = '';
      } else if (unitPrefixMatch && lastName) {
        items.push({ name: lastName, quantity, price });
        lastName = '';
      }
      continue;
    }

    const nameCandidate = cleanName(line);
    if (looksLikeName(nameCandidate)) {
      lastName = nameCandidate;
    }
  }

  return items;
}