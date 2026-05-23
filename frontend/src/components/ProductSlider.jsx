import './styling/ProductSlider.css';

export const ProductSlider = ({ images = [], currentIdx, name, onNext, onPrev, onSelectIdx, onTouchStart, onTouchEnd, onOpenLightbox }) => {
  if (!images || images.length === 0) {
    return <div className="ps-container-placeholder">Loading slider...</div>;
  }

  const currentImage = images[currentIdx] || images[0];
  const imageSrc = currentImage?.fit || currentImage?.full || currentImage;

  return (
    <div 
      className="ps-container"
      onTouchStart={onTouchStart}
      onTouchEnd={onTouchEnd}
    >
      {imageSrc && (
        <img 
          src={imageSrc} 
          alt={name} 
          className="ps-image ps-clickable" 
          onClick={onOpenLightbox}
        />
      )}
      
      {images.length > 1 && (
        <>
          <button className="ps-arrow ps-prev" onClick={onPrev}>&#8249;</button>
          <button className="ps-arrow ps-next" onClick={onNext}>&#8250;</button>
          
          <div className="ps-dots">
            {images.map((_, idx) => (
              <span 
                key={idx} 
                className={`ps-dot ${idx === currentIdx ? 'ps-active' : ''}`}
                onClick={() => onSelectIdx(idx)}
              />
            ))}
          </div>
        </>
      )}
    </div>
  );
};