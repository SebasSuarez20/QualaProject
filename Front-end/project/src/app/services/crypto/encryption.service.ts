import { Injectable } from '@angular/core';
import * as CryptoJS from 'crypto-js';

@Injectable({
  providedIn: 'root'
})
export class EncryptionService {

  private readonly TOKEN_AES = '3T&}mw.A5G2!*<z!S#_2Aa3OdHRCjTUx';
  private readonly IV_AES = "}8~*p5h'7RvL-Wr)"; 

  constructor() { }

public encryptData(value: string): string {
  if (!value) return '';

  const text = typeof value === 'string' ? value : JSON.stringify(value);
  const key = CryptoJS.enc.Utf8.parse(this.TOKEN_AES);
  const iv = CryptoJS.enc.Utf8.parse(this.IV_AES); // 16 chars exactos

  const encrypted = CryptoJS.AES.encrypt(text, key, {
    iv,
    mode: CryptoJS.mode.CBC,
    padding: CryptoJS.pad.Pkcs7
  });

  return encodeURIComponent(encrypted.toString()); 
}

public decryptData(value: string): string {
  if (!value) return '';

  const key = CryptoJS.enc.Utf8.parse(this.TOKEN_AES);
  const iv = CryptoJS.enc.Utf8.parse(this.IV_AES);

  const decodedValue = decodeURIComponent(value);

  const decrypted = CryptoJS.AES.decrypt(decodedValue, key, {
    iv,
    mode: CryptoJS.mode.CBC,
    padding: CryptoJS.pad.Pkcs7
  });

  const decryptedText = decrypted.toString(CryptoJS.enc.Utf8);
  return decryptedText;
}

}
