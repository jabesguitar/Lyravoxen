package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import java.math.BigInteger
import java.net.InetAddress
import java.net.InetSocketAddress
import java.security.KeyPairGenerator
import java.security.KeyStore
import java.security.SecureRandom
import java.security.cert.X509Certificate
import java.security.spec.ECGenParameterSpec
import java.util.Date
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit
import javax.net.ssl.KeyManagerFactory
import javax.net.ssl.SSLContext
import javax.net.ssl.SSLServerSocket
import javax.net.ssl.SSLSocket
import javax.net.ssl.X509KeyManager
import org.bouncycastle.asn1.x500.X500Name
import org.bouncycastle.asn1.x509.BasicConstraints
import org.bouncycastle.asn1.x509.ExtendedKeyUsage
import org.bouncycastle.asn1.x509.Extension
import org.bouncycastle.asn1.x509.GeneralName
import org.bouncycastle.asn1.x509.GeneralNames
import org.bouncycastle.asn1.x509.KeyPurposeId
import org.bouncycastle.asn1.x509.KeyUsage
import org.bouncycastle.cert.jcajce.JcaX509CertificateConverter
import org.bouncycastle.cert.jcajce.JcaX509ExtensionUtils
import org.bouncycastle.cert.jcajce.JcaX509v3CertificateBuilder
import org.bouncycastle.jce.provider.BouncyCastleProvider
import org.bouncycastle.operator.jcajce.JcaContentSignerBuilder
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

/**
 * Diagnostic-only control: replace the generated AndroidKeyStore self-signed certificate with
 * a CA-issued leaf while retaining the exact non-exportable AndroidKeyStore private key.
 */
@RunWith(AndroidJUnit4::class)
class PhoneBoxAndroidKeyStoreIssuedCertificateTlsControlInstrumentedTest {
    private val bc = BouncyCastleProvider()

    private fun serial(): BigInteger = BigInteger(96, SecureRandom()).abs().add(BigInteger.ONE)

    private fun issueCaCertificate(now: Date): Pair<java.security.KeyPair, X509Certificate> {
        val caKeyPair = KeyPairGenerator.getInstance("EC", bc).apply {
            initialize(ECGenParameterSpec("secp256r1"), SecureRandom())
        }.generateKeyPair()
        val caName = X500Name("CN=PhoneBox Test Issuing CA")
        val builder = JcaX509v3CertificateBuilder(
            caName, serial(), Date(now.time - 60_000L), Date(now.time + 365L * 24 * 60 * 60 * 1000),
            caName, caKeyPair.public
        )
            .addExtension(Extension.basicConstraints, true, BasicConstraints(true))
            .addExtension(
                Extension.keyUsage, true,
                KeyUsage(KeyUsage.keyCertSign or KeyUsage.cRLSign)
            )
            .addExtension(
                Extension.subjectKeyIdentifier, false,
                JcaX509ExtensionUtils().createSubjectKeyIdentifier(caKeyPair.public)
            )
        val holder = builder.build(
            JcaContentSignerBuilder("SHA256withECDSA").setProvider(bc).build(caKeyPair.private)
        )
        val certificate = JcaX509CertificateConverter().setProvider(bc).getCertificate(holder)
        certificate.checkValidity()
        certificate.verify(caKeyPair.public)
        return caKeyPair to certificate
    }

    private fun issueLeafCertificate(
        publicKey: java.security.PublicKey,
        caKeyPair: java.security.KeyPair,
        caCertificate: X509Certificate,
        now: Date
    ): X509Certificate {
        val issuer = X500Name(caCertificate.subjectX500Principal.name)
        val subject = X500Name("CN=Lyravoxen PhoneBox Issued TLS Identity")
        val extensions = JcaX509ExtensionUtils()
        val builder = JcaX509v3CertificateBuilder(
            issuer, serial(), Date(now.time - 60_000L), Date(now.time + 365L * 24 * 60 * 60 * 1000),
            subject, publicKey
        )
            .addExtension(Extension.basicConstraints, true, BasicConstraints(false))
            .addExtension(Extension.keyUsage, true, KeyUsage(KeyUsage.digitalSignature))
            .addExtension(
                Extension.extendedKeyUsage, false,
                ExtendedKeyUsage(arrayOf(KeyPurposeId.id_kp_serverAuth, KeyPurposeId.id_kp_clientAuth))
            )
            .addExtension(
                Extension.subjectAlternativeName, false,
                GeneralNames(arrayOf(
                    GeneralName(GeneralName.dNSName, "localhost"),
                    GeneralName(GeneralName.iPAddress, "127.0.0.1")
                ))
            )
            .addExtension(
                Extension.authorityKeyIdentifier, false,
                extensions.createAuthorityKeyIdentifier(caCertificate)
            )
            .addExtension(
                Extension.subjectKeyIdentifier, false,
                extensions.createSubjectKeyIdentifier(publicKey)
            )
        val holder = builder.build(
            JcaContentSignerBuilder("SHA256withECDSA").setProvider(bc).build(caKeyPair.private)
        )
        return JcaX509CertificateConverter().setProvider(bc).getCertificate(holder).apply {
            checkValidity()
            verify(caCertificate.publicKey)
        }
    }

    private fun assertIssuedCertificateServerAuth(protocol: String) {
        val trace = CopyOnWriteArrayList<String>()
        val identity = PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity(
            "lyravoxen.phonebox.issued-cert.control"
        )
        val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
        val initialFactory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm()).apply {
            init(keyStore, null)
        }
        val keyManager = initialFactory.keyManagers.filterIsInstance<X509KeyManager>().firstOrNull()
            ?: throw AssertionError("AndroidKeyStore did not expose an X509KeyManager")
        val selectedAlias = keyManager.chooseServerAlias("EC", null, null)
            ?: throw AssertionError("Default AndroidKeyStore key manager did not select an EC alias")
        val selectedKey = keyStore.getKey(selectedAlias, null) as? java.security.PrivateKey
            ?: throw AssertionError("Selected AndroidKeyStore alias has no private key")
        val selectedCertificate = keyStore.getCertificate(selectedAlias) as? X509Certificate
            ?: throw AssertionError("Selected AndroidKeyStore alias has no X.509 certificate")

        val now = Date()
        val (caKeyPair, caCertificate) = issueCaCertificate(now)
        val leafCertificate = issueLeafCertificate(
            selectedCertificate.publicKey, caKeyPair, caCertificate, now
        )

        // AndroidKeyStore keeps the private key non-exportable while allowing its certificate
        // chain to be replaced with a CA-issued chain for the same alias.
        keyStore.setKeyEntry(selectedAlias, selectedKey, null, arrayOf(leafCertificate, caCertificate))
        val refreshedStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
        val refreshedKey = refreshedStore.getKey(selectedAlias, null) as? java.security.PrivateKey
        assertNotNull(refreshedKey)
        assertNull("AndroidKeyStore private key must remain non-exportable", refreshedKey?.encoded)
        val refreshedChain = refreshedStore.getCertificateChain(selectedAlias)
        assertNotNull(refreshedChain)
        assertEquals(2, refreshedChain.size)
        assertEquals(leafCertificate.publicKey, (refreshedChain[0] as X509Certificate).publicKey)
        assertEquals(caCertificate, refreshedChain[1])

        val factory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm()).apply {
            init(refreshedStore, null)
        }
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(leafCertificate.encoded)
        trace += "issued-cert-alias=$selectedAlias"
        trace += "private-key-still-non-exportable=${refreshedKey?.encoded == null}"
        trace += "leaf-profile=bc-issued;EKU=serverAuth,clientAuth;SAN=localhost,127.0.0.1;CA=false"

        val serverContext = SSLContext.getInstance("TLS").apply {
            init(factory.keyManagers, null, SecureRandom())
        }
        val clientContext = SSLContext.getInstance("TLS").apply {
            init(null, arrayOf(PhoneBoxPinnedTrustManager(fingerprint) { trace += it }), SecureRandom())
        }
        val executor = Executors.newSingleThreadExecutor()
        var listener: SSLServerSocket? = null
        var client: SSLSocket? = null
        var serverFuture: java.util.concurrent.Future<String>? = null
        try {
            val server = serverContext.serverSocketFactory.createServerSocket(
                0, 1, InetAddress.getLoopbackAddress()
            ) as SSLServerSocket
            listener = server
            server.needClientAuth = false
            server.enabledProtocols = arrayOf(protocol)
            server.soTimeout = 10_000

            serverFuture = executor.submit<String> {
                server.accept().use { accepted ->
                    val socket = accepted as SSLSocket
                    socket.useClientMode = false
                    socket.needClientAuth = false
                    socket.enabledProtocols = arrayOf(protocol)
                    socket.soTimeout = 10_000
                    socket.startHandshake()
                    "issued-certificate-server:" + socket.session.protocol
                }
            }

            val socket = clientContext.socketFactory.createSocket() as SSLSocket
            client = socket
            socket.useClientMode = true
            socket.enabledProtocols = arrayOf(protocol)
            socket.soTimeout = 10_000
            socket.connect(InetSocketAddress(InetAddress.getLoopbackAddress(), server.localPort), 5_000)
            socket.startHandshake()
            assertEquals(protocol, socket.session.protocol)
            assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(socket.session.peerCertificates.first().encoded, fingerprint))
            assertTrue(trace.contains("client-trust-server-ok"))
            assertEquals("issued-certificate-server:" + protocol, serverFuture?.get(12, TimeUnit.SECONDS))
        } catch (failure: Throwable) {
            failure.addSuppressed(IllegalStateException(
                "AndroidKeyStore issued-certificate TLS control protocol=" + protocol +
                    " alias=" + selectedAlias + " trace=" + trace.joinToString()
            ))
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(failure::addSuppressed)
            throw failure
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
        }
    }

    @Test fun androidKeyStoreIssuedCertificateServerAuthSucceedsWithTls12() =
        assertIssuedCertificateServerAuth("TLSv1.2")

    @Test fun androidKeyStoreIssuedCertificateServerAuthSucceedsWithTls13() =
        assertIssuedCertificateServerAuth("TLSv1.3")
}
