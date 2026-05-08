export interface JwtToken {
    sub: string; // Subject (e.g., "email")
    jti: string; // JWT ID (Guid)
    email: string;
    uid: string; // User ID (Guid)
    role: string[]; // Role (User, Admin, etc.)
    nbf: number; // Not before timestamp
    exp: number; // Expiration timestamp
    iat: number; // Issued at timestamp
    iss: string; // Issuer (e.g., "CurvIdentityAPI")
    aud: string; // Audience (e.g., "CurvIdentity")
}