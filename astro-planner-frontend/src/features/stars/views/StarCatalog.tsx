import styles from './StarCatalog.module.css';

function StarCatalog() {
  return (
    <div className={styles.catalogPage}>
      <header className={styles.catalogIntro}>
        <span className={styles.eyebrow}><span aria-hidden="true">✦</span> EXPLORE THE COSMOS</span>
        <h1>A little closer<br /><em>to the stars.</em></h1>
        <p>A growing guide to the objects that make our night sky extraordinary.</p>
      </header>

      <section className={styles.comingSoonCard} aria-labelledby="catalog-status-heading">
        <div className={styles.orbitArtwork} aria-hidden="true">
          <span className={`${styles.orbit} ${styles.orbitOne}`} />
          <span className={`${styles.orbit} ${styles.orbitTwo}`} />
          <span className={`${styles.orbit} ${styles.orbitThree}`} />
          <span className={styles.catalogStar}>✦</span>
          <span className={styles.orbitDot} />
        </div>

        <div className={styles.statusContent}>
          <span className={styles.statusPill}><span /> IN DEVELOPMENT</span>
          <h2 id="catalog-status-heading">The catalog is taking shape.</h2>
          <p>
            This space is being prepared for a collection of stars and other celestial objects.
            The catalog will appear here when its data and browsing features are ready.
          </p>
          <span className={styles.smallNote}>GOOD THINGS TAKE A LITTLE COSMIC TIME</span>
        </div>
      </section>
    </div>
  );
}

export default StarCatalog;
